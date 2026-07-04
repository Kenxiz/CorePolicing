using System;
using System.Collections.Generic;
using CorePolicing.Framework.Diagnostics;
using CorePolicing.Framework.Events;

namespace CorePolicing.Framework.Incidents
{
    public sealed class IncidentManager
    {
        private readonly object _sync = new object();
        private readonly Dictionary<Guid, Incident> _incidents = new Dictionary<Guid, Incident>();
        private readonly CoreEventBus _events;
        private readonly StructuredLogger _logger;

        public IncidentManager(CoreEventBus events, StructuredLogger logger)
        {
            _events = events;
            _logger = logger;
        }

        public Incident Create(string type, string location, string summary)
        {
            Incident incident = new Incident(Guid.NewGuid(), type, location, summary);
            lock (_sync)
            {
                _incidents.Add(incident.Id, incident);
            }

            _events.Publish(new IncidentCreatedEvent(incident));
            _logger.Info("IncidentCreated", incident.Id + " " + type + " " + summary);
            return incident;
        }

        public void Advance(Guid incidentId, IncidentStage stage)
        {
            Incident incident = GetRequired(incidentId);
            incident.Stage = stage;
            incident.UpdatedUtc = DateTime.UtcNow;
            _events.Publish(new IncidentUpdatedEvent(incident, "StageChanged"));
        }

        public void SetThreat(Guid incidentId, ThreatLevel threatLevel)
        {
            Incident incident = GetRequired(incidentId);
            incident.ThreatLevel = threatLevel;
            incident.UpdatedUtc = DateTime.UtcNow;
            _events.Publish(new IncidentUpdatedEvent(incident, "ThreatChanged"));
        }

        public void AddSubject(Guid incidentId, IncidentSubject subject)
        {
            Incident incident = GetRequired(incidentId);
            incident.Subjects.Add(subject);
            incident.UpdatedUtc = DateTime.UtcNow;
            _events.Publish(new IncidentUpdatedEvent(incident, "SubjectAdded"));
        }

        public void AddEvidence(Guid incidentId, EvidenceItem evidence)
        {
            Incident incident = GetRequired(incidentId);
            incident.Evidence.Add(evidence);
            incident.UpdatedUtc = DateTime.UtcNow;
            _events.Publish(new EvidenceCollectedEvent(incident, evidence));
        }

        public void AddBackupRequest(Guid incidentId, BackupRequest request)
        {
            Incident incident = GetRequired(incidentId);
            incident.BackupRequests.Add(request);
            incident.UpdatedUtc = DateTime.UtcNow;
            _events.Publish(new BackupRequestedEvent(incident, request));
        }

        public void Complete(Guid incidentId, string disposition)
        {
            Incident incident = GetRequired(incidentId);
            incident.Status = IncidentStatus.Completed;
            incident.Stage = IncidentStage.CaseCompletion;
            incident.Disposition = disposition;
            incident.UpdatedUtc = DateTime.UtcNow;
            _events.Publish(new IncidentCompletedEvent(incident));
            _logger.Info("IncidentCompleted", incident.Id + " " + disposition);
        }

        public IList<Incident> GetActive()
        {
            List<Incident> active = new List<Incident>();
            lock (_sync)
            {
                foreach (Incident incident in _incidents.Values)
                {
                    if (incident.Status == IncidentStatus.Active)
                    {
                        active.Add(incident);
                    }
                }
            }

            return active.AsReadOnly();
        }

        public Incident TryGet(Guid incidentId)
        {
            lock (_sync)
            {
                Incident incident;
                return _incidents.TryGetValue(incidentId, out incident) ? incident : null;
            }
        }

        private Incident GetRequired(Guid incidentId)
        {
            Incident incident = TryGet(incidentId);
            if (incident == null)
            {
                throw new InvalidOperationException("Incident was not found: " + incidentId);
            }

            return incident;
        }
    }

    public sealed class Incident
    {
        public Guid Id { get; private set; }
        public string Type { get; private set; }
        public string Location { get; private set; }
        public string Summary { get; private set; }
        public IncidentStatus Status { get; set; }
        public IncidentStage Stage { get; set; }
        public ThreatLevel ThreatLevel { get; set; }
        public string Disposition { get; set; }
        public DateTime CreatedUtc { get; private set; }
        public DateTime UpdatedUtc { get; set; }
        public List<IncidentSubject> Subjects { get; private set; }
        public List<EvidenceItem> Evidence { get; private set; }
        public List<BackupRequest> BackupRequests { get; private set; }

        public Incident(Guid id, string type, string location, string summary)
        {
            Id = id;
            Type = type;
            Location = location;
            Summary = summary;
            Status = IncidentStatus.Active;
            Stage = IncidentStage.Observation;
            ThreatLevel = ThreatLevel.Unknown;
            CreatedUtc = DateTime.UtcNow;
            UpdatedUtc = CreatedUtc;
            Subjects = new List<IncidentSubject>();
            Evidence = new List<EvidenceItem>();
            BackupRequests = new List<BackupRequest>();
        }
    }

    public sealed class IncidentSubject
    {
        public string DisplayName;
        public SubjectRole Role;
        public string Notes;

        public IncidentSubject(string displayName, SubjectRole role, string notes)
        {
            DisplayName = displayName;
            Role = role;
            Notes = notes;
        }
    }

    public sealed class EvidenceItem
    {
        public string Type;
        public string Description;
        public string ChainOfCustody;
        public DateTime CollectedUtc;

        public EvidenceItem(string type, string description, string chainOfCustody)
        {
            Type = type;
            Description = description;
            ChainOfCustody = chainOfCustody;
            CollectedUtc = DateTime.UtcNow;
        }
    }

    public sealed class BackupRequest
    {
        public string UnitType;
        public string Priority;
        public string Reason;
        public DateTime RequestedUtc;

        public BackupRequest(string unitType, string priority, string reason)
        {
            UnitType = unitType;
            Priority = priority;
            Reason = reason;
            RequestedUtc = DateTime.UtcNow;
        }
    }

    public enum IncidentStatus { Active, Completed, Cancelled }
    public enum IncidentStage { Observation, InitialContact, Investigation, Search, Evidence, Backup, Pursuit, ArrestOrRelease, Documentation, CaseCompletion }
    public enum ThreatLevel { Unknown, Low, Elevated, High, Critical }
    public enum SubjectRole { Driver, Passenger, Suspect, Witness, Victim, Civilian, Officer }

    public sealed class IncidentCreatedEvent { public Incident Incident; public IncidentCreatedEvent(Incident incident) { Incident = incident; } }
    public sealed class IncidentUpdatedEvent { public Incident Incident; public string Reason; public IncidentUpdatedEvent(Incident incident, string reason) { Incident = incident; Reason = reason; } }
    public sealed class IncidentCompletedEvent { public Incident Incident; public IncidentCompletedEvent(Incident incident) { Incident = incident; } }
    public sealed class EvidenceCollectedEvent { public Incident Incident; public EvidenceItem Evidence; public EvidenceCollectedEvent(Incident incident, EvidenceItem evidence) { Incident = incident; Evidence = evidence; } }
    public sealed class BackupRequestedEvent { public Incident Incident; public BackupRequest Request; public BackupRequestedEvent(Incident incident, BackupRequest request) { Incident = incident; Request = request; } }
}
