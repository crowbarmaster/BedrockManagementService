using MinecraftService.Shared.Classes.Server.Updaters;
using MinecraftService.Shared.Classes.Service.Core;
using MinecraftService.Shared.JsonModels.Service;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace MMS_Tests.SharedTests {
    public class BedrockUpdaterTests {
        private static BedrockVersionHistoryModel CreateVersion(string version, params (string Key, string Value)[] props) => new() {
            Version = version,
            PropList = props.Select(prop => new PropInfoEntry { Key = prop.Key, Value = prop.Value }).ToList()
        };

        private static BedrockUpdater CreateUpdater(params BedrockVersionHistoryModel[] versions) {
            BedrockUpdater updater = new(null, null);
            updater.SetVersionManifest(versions);
            return updater;
        }

        [Fact]
        public void GetSimpleVersionList_ReturnsEmpty_WhenManifestEmpty() {
            Assert.Empty(CreateUpdater().GetSimpleVersionList());
        }

        [Fact]
        public void GetSimpleVersionList_OrdersByNumericVersion() {
            BedrockUpdater updater = CreateUpdater(CreateVersion("1.9.0.2"), CreateVersion("1.10.0.3"), CreateVersion("1.2.0.1"));
            string[] versions = updater.GetSimpleVersionList().Select(model => model.Version).ToArray();
            Assert.Equal(new[] { "1.2.0.1", "1.9.0.2", "1.10.0.3" }, versions);
        }

        [Fact]
        public void GetDefaultVersionPropList_ReturnsEmpty_WhenManifestEmpty() {
            Assert.Empty(CreateUpdater().GetDefaultVersionPropList());
        }

        [Fact]
        public void GetDefaultVersionPropList_UsesHighestVersion_RegardlessOfInsertionOrder() {
            BedrockUpdater updater = CreateUpdater(
                CreateVersion("1.21.1.3", ("server-port", "19132"), ("white-list", "false")),
                CreateVersion("1.26.71.1", ("server-port", "19140")),
                CreateVersion("1.10.0.7", ("server-port", "19130"), ("server-portv6", "19131")));
            List<Property> defaults = updater.GetDefaultVersionPropList();
            Assert.Single(defaults);
            Assert.Equal("19140", defaults[0].StringValue);
        }
    }
}
