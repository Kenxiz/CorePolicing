using System;
using System.Collections.Generic;
using CorePolicing.Framework.Compatibility;
using CorePolicing.Framework.Configuration;
using CorePolicing.Framework.Diagnostics;
using CorePolicing.Framework.Events;
using CorePolicing.Framework.Incidents;
using CorePolicing.Framework.Interactions;
using CorePolicing.Framework.Modules;
using CorePolicing.Framework.Providers;

namespace CorePolicing.Framework
{
    public sealed class CorePolicingRuntime : IDisposable
    {
        private readonly List<ICoreModule> _modules;
        private bool _started;

        public string GameDirectory { get; private set; }
        public CoreEventBus Events { get; private set; }
        public StructuredLogger Logger { get; private set; }
        public ConfigurationService Configuration { get; private set; }
        public IncidentManager Incidents { get; private set; }
        public ProviderManager Providers { get; private set; }
        public CompatibilityManager Compatibility { get; private set; }
        public PerformanceManager Performance { get; private set; }
        public InteractionRegistry Interactions { get; private set; }

        public CorePolicingRuntime(string gameDirectory)
        {
            if (string.IsNullOrWhiteSpace(gameDirectory))
            {
                throw new ArgumentException("A GTA V directory is required.", "gameDirectory");
            }

            GameDirectory = gameDirectory;
            Events = new CoreEventBus();
            Logger = new StructuredLogger(gameDirectory);
            Configuration = new ConfigurationService(gameDirectory, Logger);
            Incidents = new IncidentManager(Events, Logger);
            Providers = new ProviderManager(Events, Logger);
            Compatibility = new CompatibilityManager(gameDirectory, Events, Logger);
            Performance = new PerformanceManager(Events, Logger);
            Interactions = new InteractionRegistry();
            _modules = new List<ICoreModule>();

            RegisterDefaultModules();
        }

        public void Start()
        {
            if (_started)
            {
                return;
            }

            CorePolicingConfiguration config = Configuration.Load();
            CompatibilityReport report = Compatibility.Scan();
            Providers.Apply(config.Providers, report);

            for (int i = 0; i < _modules.Count; i++)
            {
                if (IsModuleEnabled(config, _modules[i].Id))
                {
                    _modules[i].Initialize(CreateContext(config));
                    Logger.Info("ModuleStarted", _modules[i].Name);
                }
            }

            _started = true;
            Events.Publish(new RuntimeStartedEvent(DateTime.UtcNow, config, report));
            Logger.Info("RuntimeStarted", "CorePolicing started.");
        }

        public void Tick()
        {
            if (!_started)
            {
                return;
            }

            Performance.BeginFrame();
            for (int i = 0; i < _modules.Count; i++)
            {
                if (_modules[i].IsRunning)
                {
                    _modules[i].Tick();
                }
            }
            Performance.EndFrame();
        }

        public void Stop()
        {
            if (!_started)
            {
                return;
            }

            for (int i = _modules.Count - 1; i >= 0; i--)
            {
                if (_modules[i].IsRunning)
                {
                    _modules[i].Shutdown();
                    Logger.Info("ModuleStopped", _modules[i].Name);
                }
            }

            Providers.Shutdown();
            _started = false;
            Events.Publish(new RuntimeStoppedEvent(DateTime.UtcNow));
            Logger.Info("RuntimeStopped", "CorePolicing stopped.");
        }

        public void RegisterModule(ICoreModule module)
        {
            if (module == null)
            {
                throw new ArgumentNullException("module");
            }

            _modules.Add(module);
        }

        public IList<ModuleDescriptor> GetModules()
        {
            List<ModuleDescriptor> descriptors = new List<ModuleDescriptor>();
            for (int i = 0; i < _modules.Count; i++)
            {
                descriptors.Add(new ModuleDescriptor(_modules[i].Id, _modules[i].Name, _modules[i].IsRunning));
            }
            return descriptors.AsReadOnly();
        }

        public void Dispose()
        {
            Stop();
        }

        private ModuleContext CreateContext(CorePolicingConfiguration config)
        {
            return new ModuleContext(GameDirectory, config, Events, Logger, Incidents, Providers, Compatibility, Performance, Interactions);
        }

        private void RegisterDefaultModules()
        {
            RegisterModule(new CompatibilityModule());
            RegisterModule(new DispatchModule());
            RegisterModule(new InteractionSystemModule());
            RegisterModule(new AiBehaviorModule());
            RegisterModule(new TrafficStopModule());
            RegisterModule(new SearchEvidenceModule());
            RegisterModule(new BackupCoordinationModule());
            RegisterModule(new PursuitManagementModule());
            RegisterModule(new RecordsModule());
        }

        private static bool IsModuleEnabled(CorePolicingConfiguration config, string moduleId)
        {
            ModuleSetting setting = config.GetModule(moduleId);
            return setting == null || setting.Enabled;
        }
    }

    public sealed class ModuleDescriptor
    {
        public string Id { get; private set; }
        public string Name { get; private set; }
        public bool IsRunning { get; private set; }

        public ModuleDescriptor(string id, string name, bool isRunning)
        {
            Id = id;
            Name = name;
            IsRunning = isRunning;
        }
    }

    public sealed class RuntimeStartedEvent
    {
        public DateTime StartedUtc { get; private set; }
        public CorePolicingConfiguration Configuration { get; private set; }
        public CompatibilityReport CompatibilityReport { get; private set; }

        public RuntimeStartedEvent(DateTime startedUtc, CorePolicingConfiguration configuration, CompatibilityReport compatibilityReport)
        {
            StartedUtc = startedUtc;
            Configuration = configuration;
            CompatibilityReport = compatibilityReport;
        }
    }

    public sealed class RuntimeStoppedEvent
    {
        public DateTime StoppedUtc { get; private set; }

        public RuntimeStoppedEvent(DateTime stoppedUtc)
        {
            StoppedUtc = stoppedUtc;
        }
    }
}
