using DigitalTwin.Core.Metadata;
using System;
using System.Collections.Generic;
using System.Text;
using Task = DigitalTwin.Core.Metadata.Task;

namespace DigitalTwin.Core.Interfaces
{
    public interface ISimulationEngine
    {
        Task<SimulationRun> Run();
        void Initialize(SimulationParameters Parameters);
        bool IsInitialized();
        SimulationParameters GetEngineParameters();
    }
}
