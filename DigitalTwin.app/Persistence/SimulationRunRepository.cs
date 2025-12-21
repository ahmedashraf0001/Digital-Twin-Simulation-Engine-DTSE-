using DigitalTwin.Core.Database;
using DigitalTwin.Core.Interfaces;
using DigitalTwin.Core.Metadata;
using Microsoft.EntityFrameworkCore;

namespace DigitalTwin.Core.Persistence
{
    public class SimulationRunRepository: DatabaseRepository<SimulationRun>, ISimulationRunRepository
    {
        public SimulationRunRepository(ContextDB context): base(context) { }

        public async System.Threading.Tasks.Task AddIfNotExistsAsync(SimulationRun run)
        {
            _set.Add(run);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Ignore the exception if it's due to a duplicate key
            }
        }
    }
}