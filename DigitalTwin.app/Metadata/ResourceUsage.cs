using System.ComponentModel.DataAnnotations;

namespace DigitalTwin.Core.Metadata
{
    public class ResourceUsage
    {
        [Key]

        public Guid Id { get; set; }
        public double IdleTime { get; set; }   // (وقت المشروع الكلي) - (TotalActiveTime)
        public double ActiveTime { get; set; } // مجموع كل الـ ActiveTimes في كل التاسكات
        public double UtilizationRate { get; set; } // نسبة مئوية: (Active / Total)
        public decimal IdleCost { get; set; }
        public decimal ActiveCost { get; set; } 
        public decimal TotalCost { get; set; } 
    }
    public class ResourceSummary
    {
        [Key]

        public Guid Id { get; set; }
        public Guid ResourceId { get; set; }
        public string ResourceName { get; set; }    
        public ResourceUsage Usage { get; set; }
    }
}
