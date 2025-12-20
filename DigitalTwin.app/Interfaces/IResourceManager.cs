using DigitalTwin.Core.Metadata;

namespace DigitalTwin.Core.Interfaces
{
    public interface IResourceManager
    {
        public bool AreResourcesAvailable(IEnumerable<ResourceRequirement> requirements);
        public void AcquireResources(IEnumerable<ResourceRequirement> requirements);
        public void ReleaseResources(IEnumerable<ResourceRequirement> requirements);
        void initialize(IEnumerable<Resource> resources);
        bool isInitialized();
        void clear();
    }
}