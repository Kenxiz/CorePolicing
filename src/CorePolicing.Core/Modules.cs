using System;
using CorePolicing.Framework.Behavior;
using CorePolicing.Framework.Compatibility;
using CorePolicing.Framework.Configuration;
using CorePolicing.Framework.Diagnostics;
using CorePolicing.Framework.Events;
using CorePolicing.Framework.Incidents;
using CorePolicing.Framework.Interactions;
using CorePolicing.Framework.Providers;

namespace CorePolicing.Framework.Modules
{
    public interface ICoreModule
    {
        string Id { get; }
        string Name { get; }
        bool IsRunning { get; }
        void Initialize(ModuleContext context);
        void Tick();
        void Shutdown();
    }

    public sealed class ModuleContext
    {
        public string GameDirectory;
        public CorePolicingConfiguration Configuration;
        public CoreEventBus Events;
        public StructuredLogger Logger;
        public IncidentManager Incidents;
        public ProviderManager Providers;
        public CompatibilityManager Compatibility;
        public PerformanceManager Performance;
        public InteractionRegistry Interactions;
        public AiBehaviorEngine Behavior;

        public ModuleContext(string gameDirectory, CorePolicingConfiguration configuration, CoreEventBus events, StructuredLogger logger, IncidentManager incidents, ProviderManager providers, CompatibilityManager compatibility, PerformanceManager performance, InteractionRegistry interactions)
        {
            GameDirectory = gameDirectory;
            Configuration = configuration;
            Events = events;
            Logger = logger;
            Incidents = incidents;
            Providers = providers;
            Compatibility = compatibility;
            Performance = performance;
            Interactions = interactions;
            Behavior = new AiBehaviorEngine();
        }
    }

    public abstract class CoreModuleBase : ICoreModule
    {
        protected ModuleContext Context;
        public abstract string Id { get; }
        public abstract string Name { get; }
        public bool IsRunning { get; private set; }

        public virtual void Initialize(ModuleContext context)
        {
            Context = context;
            IsRunning = true;
        }

        public virtual void Tick()
        {
        }

        public virtual void Shutdown()
        {
            IsRunning = false;
        }
    }

    public sealed class CompatibilityModule : CoreModuleBase
    {
        public override string Id { get { return "compatibility-manager"; } }
        public override string Name { get { return "Compatibility Manager"; } }
    }

    public sealed class DispatchModule : CoreModuleBase
    {
        public override string Id { get { return "dispatch"; } }
        public override string Name { get { return "Dispatch System"; } }

        public override void Initialize(ModuleContext context)
        {
            base.Initialize(context);
            Context.Providers.Dispatch.SendStatus("CorePolicing dispatch online.");
        }
    }

    public sealed class InteractionSystemModule : CoreModuleBase
    {
        public override string Id { get { return "interaction-system"; } }
        public override string Name { get { return "Unified Interaction System"; } }

        public override void Initialize(ModuleContext context)
        {
            base.Initialize(context);
            Context.Interactions.Register(new InteractionCommand("traffic-stop.start", "Start Traffic Stop", "Traffic Stop", 100, new[] { "Vehicle" }, null));
            Context.Interactions.Register(new InteractionCommand("subject.identify", "Request Identification", "Investigation", 90, new[] { "Pedestrian", "Driver", "Passenger" }, null));
            Context.Interactions.Register(new InteractionCommand("search.vehicle", "Search Vehicle", "Search", 80, new[] { "Vehicle" }, null));
            Context.Interactions.Register(new InteractionCommand("backup.request", "Request Backup", "Backup", 75, new[] { "Traffic Stop", "Crime Scene", "Pursuit" }, null));
            Context.Interactions.Register(new InteractionCommand("evidence.collect", "Collect Evidence", "Evidence", 70, new[] { "Crime Scene", "Vehicle", "Pedestrian" }, null));
        }
    }

    public sealed class AiBehaviorModule : CoreModuleBase
    {
        public override string Id { get { return "ai-behavior"; } }
        public override string Name { get { return "AI Behavior Engine"; } }

        public BehaviorDecision EvaluateSubject(string seed, int threatPressure, int officerProfessionalism, int backupPresence, bool observedWeapon)
        {
            CivilianPersonality personality = Context.Behavior.GeneratePersonality(seed);
            BehaviorContext behavior = new BehaviorContext(personality);
            behavior.ThreatPressure = threatPressure;
            behavior.OfficerProfessionalism = officerProfessionalism;
            behavior.BackupPresence = backupPresence;
            behavior.ObservedWeapon = observedWeapon;
            return Context.Behavior.Evaluate(behavior);
        }
    }

    public sealed class TrafficStopModule : CoreModuleBase
    {
        public override string Id { get { return "traffic-stop"; } }
        public override string Name { get { return "Traffic Stop System"; } }

        public Incident StartTrafficStop(string location, string observedViolation, string driverName)
        {
            Incident incident = Context.Incidents.Create("Traffic Stop", location, observedViolation);
            Context.Incidents.AddSubject(incident.Id, new IncidentSubject(driverName, SubjectRole.Driver, "Driver contacted for " + observedViolation));
            Context.Incidents.Advance(incident.Id, IncidentStage.InitialContact);
            Context.Providers.Dispatch.SendStatus("Traffic stop started: " + observedViolation);
            return incident;
        }
    }

    public sealed class SearchEvidenceModule : CoreModuleBase
    {
        public override string Id { get { return "search-evidence"; } }
        public override string Name { get { return "Search and Evidence System"; } }

        public void RecordEvidence(Guid incidentId, string type, string description, string collectedBy)
        {
            Context.Incidents.Advance(incidentId, IncidentStage.Evidence);
            Context.Incidents.AddEvidence(incidentId, new EvidenceItem(type, description, collectedBy));
        }
    }

    public sealed class BackupCoordinationModule : CoreModuleBase
    {
        public override string Id { get { return "backup-coordination"; } }
        public override string Name { get { return "Backup Coordination"; } }

        public override void Initialize(ModuleContext context)
        {
            base.Initialize(context);
            Context.Events.Subscribe<BackupRequestedEvent>(HandleBackupRequested);
        }

        public void Request(Guid incidentId, string unitType, string priority, string reason)
        {
            Context.Incidents.AddBackupRequest(incidentId, new BackupRequest(unitType, priority, reason));
        }

        private void HandleBackupRequested(BackupRequestedEvent item)
        {
            Context.Incidents.Advance(item.Incident.Id, IncidentStage.Backup);
            Context.Providers.Dispatch.RequestBackup(item.Incident, item.Request);
        }
    }

    public sealed class PursuitManagementModule : CoreModuleBase
    {
        public override string Id { get { return "pursuit-management"; } }
        public override string Name { get { return "Pursuit Management"; } }

        public void MarkPursuit(Guid incidentId, string reason)
        {
            Context.Incidents.SetThreat(incidentId, ThreatLevel.High);
            Context.Incidents.Advance(incidentId, IncidentStage.Pursuit);
            Context.Providers.Dispatch.SendStatus("Pursuit active: " + reason);
        }
    }

    public sealed class RecordsModule : CoreModuleBase
    {
        public override string Id { get { return "records"; } }
        public override string Name { get { return "Computer and Records System"; } }

        public string GenerateSummary(Incident incident)
        {
            return "Incident " + incident.Id + ": " + incident.Type + " at " + incident.Location + ". Evidence=" + incident.Evidence.Count + ", Subjects=" + incident.Subjects.Count + ", Disposition=" + incident.Disposition;
        }
    }
}
