using Content.Server.Atmos.EntitySystems;
using Content.Server.NodeContainer.EntitySystems;
using Content.Server.NodeContainer.NodeGroups;
using Content.Server.NodeContainer.Nodes;
using Content.Server.Popups;
using Content.Server.Power.Components;
using Content.Server.Power.EntitySystems;
using Content.Server.Singularity.Components;
using Content.Shared.Atmos;
using Content.Shared.Atmos.Components;
using Content.Shared.Examine;
using Content.Shared.Interaction;
using Content.Shared.NodeContainer.NodeGroups;
using Content.Shared.Radiation.Events;
using Content.Shared.Singularity.Components;
using Content.Shared.Timing;
using Robust.Shared.Containers;
using Robust.Shared.Timing;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Content.Server.Singularity.EntitySystems;

public sealed partial class RadiationCollectorSystem : EntitySystem
{
    [Dependency] private IGameTiming _gameTiming = default!;
    [Dependency] private PopupSystem _popupSystem = default!;
    [Dependency] private SharedAppearanceSystem _appearance = default!;
    [Dependency] private SharedContainerSystem _containerSystem = default!;
    [Dependency] private UseDelaySystem _useDelay = default!;
    [Dependency] private NodeGroupSystem _nodeGroups = default!;
    [Dependency] private AtmosphereSystem _atmos = default!;
    [Dependency] private NodeContainerSystem _nodeContainer = default!;

    private const string GasTankContainer = "gas_tank";

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<RadiationCollectorComponent, ComponentInit>(OnComponentInit);
        SubscribeLocalEvent<RadiationCollectorComponent, ActivateInWorldEvent>(OnActivate);
        SubscribeLocalEvent<RadiationCollectorComponent, OnIrradiatedEvent>(OnRadiation);
        SubscribeLocalEvent<RadiationCollectorComponent, ExaminedEvent>(OnExamined);
        SubscribeLocalEvent<RadiationCollectorComponent, GasAnalyzerScanEvent>(OnAnalyzed);
        SubscribeLocalEvent<RadiationCollectorComponent, MapInitEvent>(OnMapInit);
        SubscribeLocalEvent<RadiationCollectorComponent, EntInsertedIntoContainerMessage>(OnTankChanged);
        SubscribeLocalEvent<RadiationCollectorComponent, EntRemovedFromContainerMessage>(OnTankChanged);
        SubscribeLocalEvent<NetworkBatteryPostSync>(PostSync);
    }

    public void SetChargeModifier(EntityUid uid, float modifier, RadiationCollectorComponent? component = null)
    {
        if (!Resolve(uid, ref component))
            return;
        component.ChargeModifier = modifier;
    }

    private bool TryGetLoadedGasTank(EntityUid uid, [NotNullWhen(true)] out GasTankComponent? gasTankComponent)
    {
        gasTankComponent = null;

        if (!_containerSystem.TryGetContainer(uid, GasTankContainer, out var container) || container.ContainedEntities.Count == 0)
            return false;

        if (!TryComp(container.ContainedEntities.First(), out gasTankComponent))
            return false;

        return true;
    }

    private void OnComponentInit(EntityUid uid, RadiationCollectorComponent component, ComponentInit args)
    {
        TryGetLoadedGasTank(uid, out var gasTank);
        UpdateTankAppearance(uid, component, gasTank);
        UpdateMachineAppearance(uid, component);
    }

    private void OnMapInit(EntityUid uid, RadiationCollectorComponent component, MapInitEvent args)
    {
        TryGetLoadedGasTank(uid, out var gasTank);
        UpdateTankAppearance(uid, component, gasTank);
        UpdateMachineAppearance(uid, component);
    }

    private void OnTankChanged(EntityUid uid, RadiationCollectorComponent component, ContainerModifiedMessage args)
    {
        if (args.Container.ID != GasTankContainer)
            return;

        if (_nodeContainer.TryGetNode(uid, component.TankPipeNode, out PipeNode? collectorNode) &&
            TryComp<GasTankComponent>(args.Entity, out var tank))
        {
            switch (args)
            {
                case EntInsertedIntoContainerMessage:
                    OnInsertTank((uid, component), tank, collectorNode);
                    break;
                case EntRemovedFromContainerMessage:
                    OnRemoveTank((uid, component), tank, collectorNode);
                    break;
            }
        }

        TryGetLoadedGasTank(uid, out var gasTank);
        UpdateTankAppearance(uid, component, gasTank);
    }

    private void OnActivate(EntityUid uid, RadiationCollectorComponent component, ActivateInWorldEvent args)
    {
        if (!args.Complex)
            return;

        if (TryComp(uid, out UseDelayComponent? useDelay) && !_useDelay.TryResetDelay((uid, useDelay), true))
            return;

        ToggleCollector(uid, args.User, component);
    }

    private void OnRadiation(EntityUid uid, RadiationCollectorComponent component, OnIrradiatedEvent args)
    {
        if (!component.Enabled || component.RadiationReactiveGases == null)
            return;

        if (!TryGetGasMixture(uid, component, out var mixture))
            return;

        var charge = 0f;

        foreach (var gas in component.RadiationReactiveGases)
        {
            float reactantMol = mixture.GetMoles(gas.ReactantPrototype);
            float delta = args.TotalRads * reactantMol * gas.ReactantBreakdownRate;

            // We need to offset the huge power gains possible when using very cold gases
            // (they allow you to have a much higher molar concentrations of gas in the tank).
            // Hence power output is modified using the Michaelis-Menten equation,
            // it will heavily penalise the power output of low temperature reactions:
            // 300K = 100% power output, 73K = 49% power output, 1K = 1% power output
            float temperatureMod = 1.5f * mixture.Temperature / (150f + mixture.Temperature);
            charge += args.TotalRads * reactantMol * component.ChargeModifier * gas.PowerGenerationEfficiency * temperatureMod;

            if (delta > 0)
            {
                mixture.AdjustMoles(gas.ReactantPrototype, -Math.Min(delta, reactantMol));
            }

            if (gas.Byproduct != null)
            {
                mixture.AdjustMoles((int)gas.Byproduct, delta * gas.MolarRatio);
            }
        }

        if (TryComp<PowerSupplierComponent>(uid, out var comp))
        {
            int powerHoldoverTicks = _gameTiming.TickRate * 2; // number of ticks to hold radiation
            component.PowerTicksLeft = powerHoldoverTicks;
            comp.MaxSupply = component.Enabled ? charge : 0;
        }

        // Update appearance
        UpdatePressureIndicatorAppearance(uid, component, mixture);
    }

    private void PostSync(NetworkBatteryPostSync ev)
    {
        // This is run every power tick. Used to decrement the PowerTicksLeft counter.
        var query = EntityQueryEnumerator<RadiationCollectorComponent>();
        while (query.MoveNext(out var uid, out var component))
        {
            if (component.PowerTicksLeft > 0)
            {
                component.PowerTicksLeft -= 1;
            }
            else if (TryComp<PowerSupplierComponent>(uid, out var comp))
            {
                comp.MaxSupply = 0;
            }
        }
    }

    private void OnExamined(EntityUid uid, RadiationCollectorComponent component, ExaminedEvent args)
    {
        using (args.PushGroup(nameof(RadiationCollectorComponent)))
        {
            args.PushMarkup(Loc.GetString("power-radiation-collector-enabled", ("state", component.Enabled)));

            if (!TryGetLoadedGasTank(uid, out var gasTank))
            {
                args.PushMarkup(Loc.GetString("power-radiation-collector-gas-tank-missing"));
            }
            else
            {
                _appearance.TryGetData<int>(uid, RadiationCollectorVisuals.PressureState, out var state);

                args.PushMarkup(Loc.GetString("power-radiation-collector-gas-tank-present",
                    ("fullness", state)));
            }
        }
    }

    private void OnAnalyzed(EntityUid uid, RadiationCollectorComponent component, GasAnalyzerScanEvent args)
    {
        // Leave the scan unset so the analyzer reads the pipe node through its normal fallback.
        if (_nodeContainer.TryGetNode(uid, component.TankPipeNode, out PipeNode? port) &&
            port.NodeGroup is IPipeNet { Air.Volume: > 0f })
        {
            return;
        }

        if (!TryGetLoadedGasTank(uid, out var gasTankComponent))
            return;

        args.GasMixtures ??= new List<(string, GasMixture?)>();
        args.GasMixtures.Add((Name(uid), gasTankComponent.Air));
    }

    public void ToggleCollector(EntityUid uid, EntityUid? user = null, RadiationCollectorComponent? component = null)
    {
        if (!Resolve(uid, ref component))
            return;

        SetCollectorEnabled(uid, !component.Enabled, user, component);
    }

    public void SetCollectorEnabled(EntityUid uid, bool enabled, EntityUid? user = null, RadiationCollectorComponent? component = null)
    {
        if (!Resolve(uid, ref component, false))
            return;

        component.Enabled = enabled;

        // Show message to the player
        if (user != null)
        {
            var msg = component.Enabled ? "radiation-collector-component-use-on" : "radiation-collector-component-use-off";
            _popupSystem.PopupEntity(Loc.GetString(msg), uid);
        }

        // Update appearance
        UpdateMachineAppearance(uid, component);
    }

    private void UpdateMachineAppearance(EntityUid uid, RadiationCollectorComponent component, AppearanceComponent? appearance = null)
    {
        if (!Resolve(uid, ref appearance))
            return;

        var state = component.Enabled ? RadiationCollectorVisualState.Active : RadiationCollectorVisualState.Deactive;
        _appearance.SetData(uid, RadiationCollectorVisuals.VisualState, state, appearance);
    }

    private void UpdatePressureIndicatorAppearance(EntityUid uid, RadiationCollectorComponent component, GasMixture? mixture = null, AppearanceComponent? appearance = null)
    {
        if (!Resolve(uid, ref appearance, false))
            return;

        // gas canisters can fill tanks up to 10 atm, so we set the warning level thresholds 1/3 and 2/3 of that
        if (mixture == null || mixture.Pressure < 10)
            _appearance.SetData(uid, RadiationCollectorVisuals.PressureState, 0, appearance);

        else if (mixture.Pressure < 3.33f * Atmospherics.OneAtmosphere)
            _appearance.SetData(uid, RadiationCollectorVisuals.PressureState, 1, appearance);

        else if (mixture.Pressure < 6.66f * Atmospherics.OneAtmosphere)
            _appearance.SetData(uid, RadiationCollectorVisuals.PressureState, 2, appearance);

        else
            _appearance.SetData(uid, RadiationCollectorVisuals.PressureState, 3, appearance);
    }

    private void UpdateTankAppearance(EntityUid uid, RadiationCollectorComponent component, GasTankComponent? gasTank = null, AppearanceComponent? appearance = null)
    {
        if (!Resolve(uid, ref appearance, false))
            return;

        _appearance.SetData(uid, RadiationCollectorVisuals.TankInserted, gasTank != null, appearance);

        UpdatePressureIndicatorAppearance(uid, component, gasTank?.Air, appearance);
    }

    private bool TryGetGasMixture(EntityUid uid, RadiationCollectorComponent component, out GasMixture mixture)
    {
        mixture = default!;
        if (!_nodeContainer.TryGetNode(uid, component.TankPipeNode, out PipeNode? tankNode) ||
            tankNode.NodeGroup is not IPipeNet tankNet)
            return false;

        mixture = tankNet.Air;
        return true;
    }

    /// <summary>
    /// Tank deposits all air into the pipe network when inserted.
    /// </summary>
    private void OnInsertTank(Entity<RadiationCollectorComponent> collector, GasTankComponent tank, PipeNode node)
    {
        _atmos.Merge(node.Air, tank.Air);
        tank.Air.Clear();
    }

    /// <summary>
    /// When removed, the tank leaves with all the air that it would have inside the container.
    /// </summary>
    private void OnRemoveTank(Entity<RadiationCollectorComponent> collector, GasTankComponent tank, PipeNode node)
    {
        var tankVolume = tank.Air.Volume;
        var fraction = tankVolume / (node.Air.Volume + tankVolume);
        var withdrawn = node.Air.RemoveRatio(fraction);
        withdrawn.Volume = tankVolume;
        tank.Air = withdrawn;
    }
}
