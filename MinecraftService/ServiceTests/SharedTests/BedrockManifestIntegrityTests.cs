using MinecraftService.Shared.JsonModels.Service;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace MMS_Tests.SharedTests {
    public class BedrockManifestIntegrityTests {
        private const string ManifestFileName = "bedrock_version_prop_manifest.json";

        private static List<BedrockVersionHistoryModel> LoadManifest() {
            DirectoryInfo dir = new(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "MMS_Files", ManifestFileName))) {
                dir = dir.Parent;
            }
            Assert.NotNull(dir);
            return JsonConvert.DeserializeObject<List<BedrockVersionHistoryModel>>(File.ReadAllText(Path.Combine(dir.FullName, "MMS_Files", ManifestFileName)));
        }

        [Fact]
        public void Manifest_ParsesAndIsNotEmpty() {
            Assert.NotEmpty(LoadManifest());
        }

        [Fact]
        public void Manifest_VersionsAreUniqueAndParseable() {
            List<BedrockVersionHistoryModel> manifest = LoadManifest();
            Assert.Equal(manifest.Count, manifest.Select(model => model.Version).Distinct().Count());
            Assert.All(manifest, model => Assert.True(Version.TryParse(model.Version, out _), $"Unparseable version {model.Version}"));
        }

        [Fact]
        public void Manifest_EveryEntryHasServerPort() {
            Assert.All(LoadManifest(), model => Assert.Contains(model.PropList, prop => prop.Key == "server-port"));
        }
    }
}
