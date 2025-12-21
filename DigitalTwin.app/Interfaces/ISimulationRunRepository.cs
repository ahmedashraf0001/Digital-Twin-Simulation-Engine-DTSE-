using DigitalTwin.Core.Metadata;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalTwin.Core.Interfaces
{
    public interface ISimulationRunRepository : IDatabaseRepository<SimulationRun>
    {
        System.Threading.Tasks.Task AddIfNotExistsAsync(SimulationRun run);
    }
}
