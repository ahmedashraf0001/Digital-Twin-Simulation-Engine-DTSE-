using Digital_Twin.Metadata;
using System;
using System.Collections.Generic;
using System.Text;
using Task = Digital_Twin.Metadata.Task;

namespace Digital_Twin.Interfaces
{
    public interface ISimulationEngine
    {
        Task<SimulationResult> Run();
        void Initialize(SimulationParameters Parameters);
        bool IsInitialized();
    }
}
