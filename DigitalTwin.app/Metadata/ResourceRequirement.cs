using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DigitalTwin.Core.Metadata
{
    public class ResourceRequirement
    {
        [Key]
        public Guid ResourceId { get; set; }
        public int RequiredQuantity { get; set; }
    }
}
