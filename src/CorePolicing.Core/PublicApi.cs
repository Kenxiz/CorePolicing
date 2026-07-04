using System;
using CorePolicing.Framework.Incidents;

namespace CorePolicing.Framework.Api
{
    public interface ICorePolicingApi
    {
        Incident CreateIncident(string type, string location, string summary);
        void AddEvidence(Guid incidentId, string type, string description, string chainOfCustody);
        void RequestBackup(Guid incidentId, string unitType, string priority, string reason);
        void CompleteIncident(Guid incidentId, string disposition);
    }

    public sealed class CorePolicingApi : ICorePolicingApi
    {
        private readonly CorePolicingRuntime _runtime;

        public CorePolicingApi(CorePolicingRuntime runtime)
        {
            if (runtime == null)
            {
                throw new ArgumentNullException("runtime");
            }

            _runtime = runtime;
        }

        public Incident CreateIncident(string type, string location, string summary)
        {
            return _runtime.Incidents.Create(type, location, summary);
        }

        public void AddEvidence(Guid incidentId, string type, string description, string chainOfCustody)
        {
            _runtime.Incidents.AddEvidence(incidentId, new EvidenceItem(type, description, chainOfCustody));
        }

        public void RequestBackup(Guid incidentId, string unitType, string priority, string reason)
        {
            _runtime.Incidents.AddBackupRequest(incidentId, new BackupRequest(unitType, priority, reason));
        }

        public void CompleteIncident(Guid incidentId, string disposition)
        {
            _runtime.Incidents.Complete(incidentId, disposition);
        }
    }
}
