using DigitalTwin.Core.Interfaces;
using DigitalTwin.Core.Metadata;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalTwin.Core.Infrastructure
{
    public class ResourceManager: IResourceManager
    {
        private readonly Dictionary<Guid, Resource> _resources;
        public ResourceManager()
        {
            _resources = new Dictionary<Guid, Resource>();
        }
        public void initialize(IEnumerable<Resource> resources)
        {
            if(resources == null)
            {
                throw new ArgumentNullException(nameof(resources));
            }
            clear();
            foreach (var res in resources)
            {
                _resources[res.Id] = res;
            }
        }
        public bool isInitialized()
        {
            return _resources.Count > 0;
        }
        public void clear()
        {
            _resources?.Clear();
        } 
        public bool AreResourcesAvailable(IEnumerable<ResourceRequirement> requirements)
        {
            if( !isInitialized())
            {
                throw new Exception("Resource Manager not initialized");
            }
            return requirements.All(req =>
                _resources.TryGetValue(req.ResourceId, out var res) &&
                res.Available >= req.RequiredQuantity);
        }

        public void AcquireResources(IEnumerable<ResourceRequirement> requirements)
        {
            if (!isInitialized())
            {
                throw new Exception("Resource Manager not initialized");
            }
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
            if (!isInitialized())
            {
                throw new Exception("Resource Manager not initialized");
            }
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
