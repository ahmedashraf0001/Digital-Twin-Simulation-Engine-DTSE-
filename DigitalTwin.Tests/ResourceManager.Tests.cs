using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xunit;
using DigitalTwin.Core.Infrastructure;
using DigitalTwin.Core.Metadata;

namespace DigitalTwin.UnitTest
{
    public class ResourceManagerTests
    {
        private Resource CreateResource(int available = 10)
        {
            return new Resource
            {
                Id = Guid.NewGuid(),
                Available = available,
                Status = ResourceStatus.Released
            };
        }

        private ResourceRequirement CreateRequirement(Guid resourceId, int qty)
        {
            return new ResourceRequirement
            {
                ResourceId = resourceId,
                RequiredQuantity = qty
            };
        }


        [Fact]
        public void Initialize_WithResources_ManagerIsInitialized()
        {
            var manager = new ResourceManager();
            var resource = CreateResource();

            manager.initialize(new[] { resource });

            Assert.True(manager.isInitialized());
        }


        [Fact]
        public void AreResourcesAvailable_WithoutInitialization_ThrowsException()
        {
            var manager = new ResourceManager();

            Assert.Throws<Exception>(() =>
                manager.AreResourcesAvailable(Enumerable.Empty<ResourceRequirement>())
            );
        }

        [Fact]
        public void AreResourcesAvailable_EnoughResources_ReturnsTrue()
        {
            var manager = new ResourceManager();
            var resource = CreateResource(available: 10);

            manager.initialize(new[] { resource });

            var req = CreateRequirement(resource.Id, 5);

            var result = manager.AreResourcesAvailable(new[] { req });

            Assert.True(result);
        }

        [Fact]
        public void AreResourcesAvailable_NotEnoughResources_ReturnsFalse()
        {
            var manager = new ResourceManager();
            var resource = CreateResource(available: 3);

            manager.initialize(new[] { resource });

            var req = CreateRequirement(resource.Id, 5);

            var result = manager.AreResourcesAvailable(new[] { req });

            Assert.False(result);
        }

        [Fact]
        public void AreResourcesAvailable_ResourceNotFound_ReturnsFalse()
        {
            var manager = new ResourceManager();
            manager.initialize(Array.Empty<Resource>());

            var req = CreateRequirement(Guid.NewGuid(), 1);

            Assert.Throws<Exception>(() =>
                manager.AreResourcesAvailable(new[] { req })
                );
        }


        [Fact]
        public void AcquireResources_WithoutInitialization_ThrowsException()
        {
            var manager = new ResourceManager();

            Assert.Throws<Exception>(() =>
                manager.AcquireResources(Enumerable.Empty<ResourceRequirement>())
            );
        }

        [Fact]
        public void AcquireResources_InsufficientResources_ThrowsException()
        {
            var manager = new ResourceManager();
            var resource = CreateResource(available: 2);

            manager.initialize(new[] { resource });

            var req = CreateRequirement(resource.Id, 5);

            Assert.Throws<Exception>(() =>
                manager.AcquireResources(new[] { req })
            );
        }

        [Fact]
        public void AcquireResources_EnoughResources_DecreasesAvailabilityAndMarksInUse()
        {
            var manager = new ResourceManager();
            var resource = CreateResource(available: 10);

            manager.initialize(new[] { resource });

            var req = CreateRequirement(resource.Id, 4);

            manager.AcquireResources(new[] { req });

            Assert.Equal(6, resource.Available);
            Assert.Equal(ResourceStatus.InUse, resource.Status);
        }


        [Fact]
        public void ReleaseResources_WithoutInitialization_ThrowsException()
        {
            var manager = new ResourceManager();

            Assert.Throws<Exception>(() =>
                manager.ReleaseResources(Enumerable.Empty<ResourceRequirement>())
            );
        }

        [Fact]
        public void ReleaseResources_ExistingResource_IncreasesAvailabilityAndMarksReleased()
        {
            var manager = new ResourceManager();
            var resource = CreateResource(available: 5);

            manager.initialize(new[] { resource });

            var req = CreateRequirement(resource.Id, 3);

            manager.ReleaseResources(new[] { req });

            Assert.Equal(8, resource.Available);
            Assert.Equal(ResourceStatus.Released, resource.Status);
        }

        [Fact]
        public void ReleaseResources_ResourceNotFound_DoesNotThrow()
        {
            var manager = new ResourceManager();
            manager.initialize(Array.Empty<Resource>());

            var req = CreateRequirement(Guid.NewGuid(), 2);

            Assert.Throws<Exception>(() =>
                manager.ReleaseResources(new[] { req })
            );
        }
    }
}
