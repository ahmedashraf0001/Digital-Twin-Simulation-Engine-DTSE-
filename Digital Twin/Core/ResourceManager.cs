using Digital_Twin.Interfaces;
using Digital_Twin.Metadata;
using System;
using System.Collections.Generic;
using System.Text;

namespace Digital_Twin.Core
{
    public class ResourceManager: IResourceManager
    {
        private readonly Dictionary<Guid, Resource> _resources;
        public ResourceManager(IEnumerable<Resource> resources)
        {
            _resources = resources.ToDictionary(r => r.Id);
        }

        public bool AreResourcesAvailable(IEnumerable<ResourceRequirement> requirements)
        {
            return requirements.All(req =>
                _resources.TryGetValue(req.ResourceId, out var res) &&
                res.Available >= req.RequiredQuantity);
        }

        public void AcquireResources(IEnumerable<ResourceRequirement> requirements)
        {
            if (!AreResourcesAvailable(requirements))
                throw new Exception("Insufficient Resources");

            foreach (var req in requirements)
            {
                _resources[req.ResourceId].Available -= req.RequiredQuantity;
                _resources[req.ResourceId].Status = ResourceStatus.InUse;
            }
        }

        public void ReleaseResources(IEnumerable<ResourceRequirement> requirements)
        {
            foreach (var req in requirements)
            {
                if (_resources.TryGetValue(req.ResourceId, out var res))
                {
                    res.Available += req.RequiredQuantity;
                    res.Status = ResourceStatus.Released;
                }
            }
        }
    }
}
