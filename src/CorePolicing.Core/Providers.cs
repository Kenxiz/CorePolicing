using System;
using CorePolicing.Framework.Compatibility;
using CorePolicing.Framework.Configuration;
using CorePolicing.Framework.Diagnostics;
using CorePolicing.Framework.Events;
using CorePolicing.Framework.Incidents;

namespace CorePolicing.Framework.Providers
{
    public sealed class ProviderManager
    {
        private readonly CoreEventBus _events;
        private readonly StructuredLogger _logger;
        private IDispatchProvider _dispatch;

        public ProviderManager(CoreEventBus events, StructuredLogger logger)
        {
            _events = events;
            _logger = logger;
            _dispatch = new DisabledDispatchProvider();
        }

        public IDispatchProvider Dispatch
        {
            get { return _dispatch; }
        }

        public void Apply(ProviderSettings settings, CompatibilityReport report)
        {
            if (StringComparer.OrdinalIgnoreCase.Equals(settings.DispatchProvider, "NexusDispatch"))
            {
                _dispatch = report.IsInstalled("Nexus Dispatch") ? (IDispatchProvider)new NexusDispatchProvider() : new CoreDispatchProvider();
            }
            else if (StringComparer.OrdinalIgnoreCase.Equals(settings.DispatchProvider, "Disabled"))
            {
                _dispatch = new DisabledDispatchProvider();
            }
            else
            {
                _dispatch = new CoreDispatchProvider();
            }

            _dispatch.Initialize(_events, _logger);
            _events.Publish(new ProviderChangedEvent("Dispatch", _dispatch.Name));
            _logger.Info("Provider", "Dispatch provider: " + _dispatch.Name);
        }

        public void Shutdown()
        {
            if (_dispatch != null)
            {
                _dispatch.Shutdown();
            }
        }
    }

    public interface IDispatchProvider
    {
        string Name { get; }
        bool IsAvailable { get; }
        void Initialize(CoreEventBus events, StructuredLogger logger);
        void SendStatus(string status);
        void RequestBackup(Incident incident, BackupRequest request);
        void Shutdown();
    }

    public sealed class CoreDispatchProvider : IDispatchProvider
    {
        private CoreEventBus _events;
        private StructuredLogger _logger;

        public string Name { get { return "CorePolicing Dispatch"; } }
        public bool IsAvailable { get { return true; } }

        public void Initialize(CoreEventBus events, StructuredLogger logger)
        {
            _events = events;
            _logger = logger;
        }

        public void SendStatus(string status)
        {
            _logger.Info("DispatchStatus", status);
            _events.Publish(new DispatchMessageEvent("CorePolicing", status));
        }

        public void RequestBackup(Incident incident, BackupRequest request)
        {
            string message = request.UnitType + " requested for " + incident.Type + " (" + request.Priority + ")";
            SendStatus(message);
        }

        public void Shutdown()
        {
        }
    }

    public sealed class NexusDispatchProvider : IDispatchProvider
    {
        private StructuredLogger _logger;

        public string Name { get { return "Nexus Dispatch"; } }
        public bool IsAvailable { get { return true; } }

        public void Initialize(CoreEventBus events, StructuredLogger logger)
        {
            _logger = logger;
            _logger.Info("NexusDispatch", "Nexus Dispatch bridge initialized.");
        }

        public void SendStatus(string status)
        {
            _logger.Info("NexusDispatch", "Forwarded status: " + status);
        }

        public void RequestBackup(Incident incident, BackupRequest request)
        {
            _logger.Info("NexusDispatch", "Forwarded backup request for incident " + incident.Id);
        }

        public void Shutdown()
        {
        }
    }

    public sealed class DisabledDispatchProvider : IDispatchProvider
    {
        public string Name { get { return "Disabled"; } }
        public bool IsAvailable { get { return false; } }
        public void Initialize(CoreEventBus events, StructuredLogger logger) { }
        public void SendStatus(string status) { }
        public void RequestBackup(Incident incident, BackupRequest request) { }
        public void Shutdown() { }
    }

    public sealed class ProviderChangedEvent
    {
        public string ProviderType;
        public string ProviderName;
        public ProviderChangedEvent(string providerType, string providerName) { ProviderType = providerType; ProviderName = providerName; }
    }

    public sealed class DispatchMessageEvent
    {
        public string Source;
        public string Message;
        public DispatchMessageEvent(string source, string message) { Source = source; Message = message; }
    }
}
