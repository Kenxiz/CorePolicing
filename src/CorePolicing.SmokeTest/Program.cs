using System;
using System.IO;
using CorePolicing.Framework;
using CorePolicing.Framework.Api;
using CorePolicing.Framework.Incidents;

namespace CorePolicing.SmokeTest
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            string gameDirectory = args.Length > 0 ? args[0] : Path.Combine(Path.GetTempPath(), "CorePolicingSmoke");
            Directory.CreateDirectory(gameDirectory);
            File.WriteAllText(Path.Combine(gameDirectory, "GTA5.exe"), "smoke-test-placeholder");

            using (CorePolicingRuntime runtime = new CorePolicingRuntime(gameDirectory))
            {
                runtime.Start();
                ICorePolicingApi api = new CorePolicingApi(runtime);
                Incident incident = api.CreateIncident("Traffic Stop", "Alta St", "Observed red-light violation");
                api.AddEvidence(incident.Id, "Observation", "Dashcam recorded violation", "Officer");
                api.RequestBackup(incident.Id, "Patrol", "Routine", "Second unit for traffic stop");
                runtime.Tick();
                api.CompleteIncident(incident.Id, "Citation issued");

                if (runtime.Incidents.GetActive().Count != 0)
                {
                    Console.Error.WriteLine("Expected no active incidents after completion.");
                    return 1;
                }
            }

            Console.WriteLine("CorePolicing smoke test passed.");
            return 0;
        }
    }
}
