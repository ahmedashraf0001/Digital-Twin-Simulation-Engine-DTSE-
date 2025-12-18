using Digital_Twin.Core;
using Digital_Twin.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Digital_Twin
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. تعريف الموارد
            var techId = Guid.NewGuid();
            var benchId = Guid.NewGuid();

            var resources = new List<Resource>
            {
                new Resource { Id = techId, Name = "Technician", Capacity = 2, Available = 2 },
                new Resource { Id = benchId, Name = "Test-Bench", Capacity = 1, Available = 1 }
            };

            // 2. تعريف التاسكات (Drone Project)
            var tasks = new List<Digital_Twin.Metadata.Task>();

            // --- Track A: Hardware ---
            var frameId = Guid.NewGuid();
            tasks.Add(CreateTask(frameId, "Frame Fabrication", 6, new List<Guid>(), techId, 1));

            var motorsId = Guid.NewGuid();
            tasks.Add(CreateTask(motorsId, "Motor Mounting", 4, new List<Guid> { frameId }, techId, 1));

            // --- Track B: Electronics ---
            var pcbId = Guid.NewGuid();
            tasks.Add(CreateTask(pcbId, "PCB Assembly", 5, new List<Guid>(), techId, 1));

            var sensorsId = Guid.NewGuid();
            tasks.Add(CreateTask(sensorsId, "Sensor Integration", 3, new List<Guid> { pcbId }, techId, 1));

            // --- Track C: Software ---
            var swId = Guid.NewGuid();
            tasks.Add(CreateTask(swId, "Firmware Coding", 10, new List<Guid>(), techId, 1));

            // --- Final Stages ---
            var assemblyId = Guid.NewGuid();
            // تجميع محتاج الهيكل (motorsId) والإلكترونيات (sensorsId)
            tasks.Add(CreateTask(assemblyId, "Final Assembly", 5, new List<Guid> { motorsId, sensorsId }, techId, 2));

            var testingId = Guid.NewGuid();
            // اختبار محتاج التجميع (assemblyId) والسوفت وير (swId)
            var testingTask = CreateTask(testingId, "Quality Control Test", 7, new List<Guid> { assemblyId, swId }, techId, 1);
            testingTask.RequiredResources.Add(new ResourceRequirement { ResourceId = benchId, RequiredQuantity = 1 });
            tasks.Add(testingTask);

            // 3. التشغيل
            var process = new ProcessDefinition { Tasks = tasks, Resources = resources };
            var engine = new SimulationEngine(process);

            Console.WriteLine("Running Complex Drone Production Simulation...");
            var result = engine.Run();

            // 4. عرض النتائج
            PrintResults(result, resources);
            Console.ReadKey();
        }

        // Helper Method لتبسيط إنشاء التاسكات
        static Digital_Twin.Metadata.Task CreateTask(Guid id, string name, double duration, List<Guid> deps, Guid resId, int qty)
        {
            return new Digital_Twin.Metadata.Task
            {
                Id = id,
                Name = name,
                Duration = duration,
                Dependancies = deps,
                RequiredResources = new List<ResourceRequirement> {
                    new ResourceRequirement { ResourceId = resId, RequiredQuantity = qty }
                }
            };
        }

        static void PrintResults(SimulationResult result, List<Resource> resList)
        {
            Console.WriteLine($"Status: {result.Status}");
            Console.WriteLine($"Total Duration: {result.TotalDuration}");
            Console.WriteLine("\nDetailed Timeline (Sorted by Finish Time):");

            foreach (var exec in result.ExecutedTasks.OrderBy(e => e.EndTime))
            {
                Console.WriteLine($"[{exec.StartTime} -> {exec.EndTime}] - {exec.Name}");
            }

            Console.WriteLine("\nBottleneck Analysis:");
            var resName = resList.First(r => r.Id == result.BottleneckResource.Key).Name;
            Console.WriteLine($"The primary bottleneck is [{resName}] with total delay of {result.BottleneckResource.Value}s");
        }
    }
}