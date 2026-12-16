using MinecraftService.Shared.Classes.Server.Configurations;
using MinecraftService.Shared.Classes.Service.Core;
using System.Collections.Generic;
using Xunit;
using static MinecraftService.Shared.Classes.Service.Core.SharedStringBase;

namespace MMS_Tests.SharedTests {
    public class BedrockConfigurationTests {
        private static BedrockConfiguration CreateServer(string portV4, string portV6 = null) {
            BedrockConfiguration server = new(null, null, null) {
                ServerPropList = new List<Property> {
                    new(MmsDependServerPropStrings[MmsDependServerPropKeys.PortI4], portV4)
                }
            };
            if (portV6 != null) {
                server.ServerPropList.Add(new(MmsDependServerPropStrings[MmsDependServerPropKeys.PortI6], portV6));
            }
            return server;
        }

        [Fact]
        public void Verify_IsPrimaryServer_True_ForDefaultPortV4() {
            Assert.True(CreateServer("19132").IsPrimaryServer());
        }

        [Fact]
        public void Verify_IsPrimaryServer_True_ForDefaultPortV6() {
            Assert.True(CreateServer("19142", "19133").IsPrimaryServer());
        }

        [Fact]
        public void Verify_IsPrimaryServer_False_WhenPortV6KeyRemoved() {
            Assert.False(CreateServer("19142").IsPrimaryServer());
        }

        [Fact]
        public void Verify_TryGetProp_ReturnsNull_WhenKeyMissing() {
            Assert.Null(CreateServer("19142").TryGetProp(MmsDependServerPropKeys.PortI6));
        }
    }
}
