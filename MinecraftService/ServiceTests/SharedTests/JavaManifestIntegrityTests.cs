using MinecraftService.Shared.JsonModels.Service;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace MMS_Tests.SharedTests {
    public class JavaManifestIntegrityTests {
        private const string ManifestFileName = "java_version_prop_manifest.json";

        private static List<JavaVersionHistoryModel> LoadManifest() {
            DirectoryInfo dir = new(System.AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "MMS_Files", ManifestFileName))) {
                dir = dir.Parent;
            }
            Assert.NotNull(dir);
            return JsonConvert.DeserializeObject<List<JavaVersionHistoryModel>>(File.ReadAllText(Path.Combine(dir.FullName, "MMS_Files", ManifestFileName)));
        }

        [Fact]
        public void Manifest_ParsesAndIsNotEmpty() {
            Assert.NotEmpty(LoadManifest());
        }

        [Fact]
        public void Manifest_VersionsAreUnique() {
            List<JavaVersionHistoryModel> manifest = LoadManifest();
            Assert.Equal(manifest.Count, manifest.Select(model => model.Version).Distinct().Count());
        }

        [Fact]
        public void Manifest_HasAtLeastOneRelease() {
            Assert.Contains(LoadManifest(), model => !model.IsBeta);
        }
    }
}
