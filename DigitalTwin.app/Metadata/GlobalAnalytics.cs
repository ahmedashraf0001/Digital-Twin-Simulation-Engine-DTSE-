namespace DigitalTwin.Core.Metadata
{
    public class GlobalAnalytics
    {
        public int TotalSimulationsCount { get; set; }

        // الموارد وتكرارها كـ Bottleneck
        public Dictionary<string, int> BottleneckHotspots { get; set; }

        // متوسط استهلاك كل مورد (Resource Name -> Average Utilization %)
        public Dictionary<string, double> ResourceUtilizationBenchmarks { get; set; }

        public decimal AverageTotalCost { get; set; }
        public decimal TotalIdleCostSpent { get; set; }

        // أسرع تجربة تمت (Duration)
        public PerformanceMilestone BestPerformingDuration { get; set; }

        // التجربة الأكثر توفيراً (Cost)
        public PerformanceMilestone MostCostEffectiveRun { get; set; }
    }
    public class PerformanceMilestone
    {
        public Guid SimulationId { get; set; }
        public string SimulationName { get; set; } // لو عندك اسم للسيناريو
        public double Value { get; set; }          // الرقم (سواء تكلفة أو ثواني)
        public string FormattedValue { get; set; } // اختياري: عشان يظهر "04:30:00" أو "$1,200"
    }
}