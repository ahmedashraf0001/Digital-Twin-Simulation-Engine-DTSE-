using Digital_Twin.Metadata;

namespace Digital_Twin.Interfaces
{
    public interface IResourceManager
    {
        public bool AreResourcesAvailable(IEnumerable<ResourceRequirement> requirements);
        public void AcquireResources(IEnumerable<ResourceRequirement> requirements);
        public void ReleaseResources(IEnumerable<ResourceRequirement> requirements);
    }
}