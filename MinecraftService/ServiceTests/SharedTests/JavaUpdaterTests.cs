using MinecraftService.Shared.Classes.Server.Updaters;
using MinecraftService.Shared.Classes.Service.Core;
using MinecraftService.Shared.JsonModels.Service;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace MMS_Tests.SharedTests {
    public class JavaUpdaterTests {
        private static JavaVersionHistoryModel CreateVersion(string version, bool isBeta, params (string Key, string Value)[] props) => new() {
            Version = version,
            IsBeta = isBeta,
            PropList = props.Select(prop => new PropInfoEntry { Key = prop.Key, Value = prop.Value }).ToList()
        };

        private static JavaUpdater CreateUpdater(params JavaVersionHistoryModel[] versions) {
            if (!SharedStringBase.MmsDirectoryStrings.ContainsKey(SharedStringBase.ServiceDirectoryKeys.WorkingDirectory)) {
                SharedStringBase.MmsDirectoryStrings.Add(SharedStringBase.ServiceDirectoryKeys.WorkingDirectory, System.AppContext.BaseDirectory.TrimEnd('\\'));
            }
            JavaUpdater updater = new(null, null);
            updater.SetVersionManifest(versions);
            return updater;
        }

        [Fact]
        public void GetSimpleVersionList_ReturnsEmpty_WhenManifestEmpty() {
            Assert.Empty(CreateUpdater().GetSimpleVersionList());
        }

        [Fact]
        public void GetSimpleVersionList_PreservesManifestOrder() {
            JavaUpdater updater = CreateUpdater(CreateVersion("1.2.5", false), CreateVersion("1.21.4", false), CreateVersion("26.1", false));
            string[] versions = updater.GetSimpleVersionList().Select(model => model.Version).ToArray();
            Assert.Equal(new[] { "1.2.5", "1.21.4", "26.1" }, versions);
        }

        [Fact]
        public void GetJavaVersionModel_ReturnsNull_ForUnknownVersion() {
            Assert.Null(CreateUpdater(CreateVersion("1.21.4", false)).GetJavaVersionModel("9.9.9"));
        }

        [Fact]
        public void GetVersionPropList_ReturnsEmpty_ForUnknownVersion() {
            Assert.Empty(CreateUpdater(CreateVersion("1.21.4", false, ("server-port", "25565"))).GetVersionPropList("9.9.9"));
        }

        [Fact]
        public void GetVersionPropList_ReturnsProps_ForKnownVersion() {
            List<Property> props = CreateUpdater(CreateVersion("1.21.4", false, ("server-port", "25565"))).GetVersionPropList("1.21.4");
            Assert.Single(props);
            Assert.Equal("25565", props[0].StringValue);
        }

        [Fact]
        public void GetDefaultVersionPropList_ReturnsEmpty_WhenManifestEmpty() {
            Assert.Empty(CreateUpdater().GetDefaultVersionPropList());
        }

        [Fact]
        public void GetDefaultVersionPropList_UsesLastRelease_SkippingSnapshots() {
            JavaUpdater updater = CreateUpdater(
                CreateVersion("1.21.4", false, ("server-port", "25565")),
                CreateVersion("1.21.5", false, ("server-port", "25566")),
                CreateVersion("1.21.6-rc1", true, ("server-port", "25567")));
            List<Property> defaults = updater.GetDefaultVersionPropList();
            Assert.Single(defaults);
            Assert.Equal("25566", defaults[0].StringValue);
        }

        [Fact]
        public void GetDefaultVersionPropList_ReturnsEmpty_WhenOnlySnapshots() {
            Assert.Empty(CreateUpdater(CreateVersion("1.21.6-rc1", true, ("server-port", "25567"))).GetDefaultVersionPropList());
        }

        [Fact]
        public void SetVersionManifest_ReplacesPreviousEntries() {
            JavaUpdater updater = CreateUpdater(CreateVersion("1.21.4", false));
            updater.SetVersionManifest(new[] { CreateVersion("26.4", false) });
            Assert.Null(updater.GetJavaVersionModel("1.21.4"));
            Assert.NotNull(updater.GetJavaVersionModel("26.4"));
        }

        [Fact]
        public void JdkDirectoryAndDownload_TargetJdk25() {
            Assert.Equal("Jdk25", SharedStringBase.MmsDirectoryStrings[SharedStringBase.ServiceDirectoryKeys.Jdk25Path]);
            Assert.Equal("Jdk25\\bin", SharedStringBase.MmsDirectoryStrings[SharedStringBase.ServiceDirectoryKeys.Jdk25BinPath]);
            Assert.Contains("jdk-25", SharedStringBase.MmsUrlStrings[SharedStringBase.MmsUrlKeys.Jdk25DownloadLink]);
        }
    }
}
