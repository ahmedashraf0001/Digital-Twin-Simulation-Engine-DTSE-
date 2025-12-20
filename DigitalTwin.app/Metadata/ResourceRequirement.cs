using System;
using System.Collections.Generic;
using System.Text;

namespace Digital_Twin.Metadata
{
    public class ResourceRequirement
    {
        public Guid ResourceId { get; set; }
        public int RequiredQuantity { get; set; }
    }
}
