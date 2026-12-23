using MinecraftService.Shared.Classes.Service.Core;
using MinecraftService.Shared.Utilities;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace MMS_Tests.SharedTests {
    public class MinecraftFilePropReconcileTests {
        private static List<Property> Schema() => new() {
            new("server-port", "19132"),
            new("allow-list", "false"),
            new("level-name", "Bedrock level"),
        };

        [Fact]
        public void ReconcilePropList_ReturnsCurrentList_WhenSchemaEmpty() {
            List<Property> current = new() { new("server-portv6", "19133") };
            List<Property> result = MinecraftFileUtilities.ReconcilePropList(current, new List<Property>());
            Assert.Same(current, result);
        }

        [Fact]
        public void ReconcilePropList_DropsKeysAbsentFromSchema() {
            List<Property> current = new() { new("server-port", "19132"), new("server-portv6", "19133") };
            List<Property> result = MinecraftFileUtilities.ReconcilePropList(current, Schema());
            Assert.DoesNotContain(result, prop => prop.KeyName == "server-portv6");
        }

        [Fact]
        public void ReconcilePropList_AddsMissingKeysWithSchemaDefaults() {
            List<Property> current = new() { new("server-port", "19132") };
            Property added = MinecraftFileUtilities.ReconcilePropList(current, Schema()).First(prop => prop.KeyName == "level-name");
            Assert.Equal("Bedrock level", added.StringValue);
        }

        [Fact]
        public void ReconcilePropList_PreservesUserValues_AndKeepsSchemaDefault() {
            List<Property> current = new() { new("server-port", "19140") };
            Property kept = MinecraftFileUtilities.ReconcilePropList(current, Schema()).First(prop => prop.KeyName == "server-port");
            Assert.Equal("19140", kept.StringValue);
            Assert.Equal("19132", kept.DefaultValue);
        }

        [Fact]
        public void ReconcilePropList_RenamesLegacyWhiteList_ToAllowList() {
            List<Property> current = new() { new("white-list", "true") };
            List<Property> result = MinecraftFileUtilities.ReconcilePropList(current, Schema());
            Assert.DoesNotContain(result, prop => prop.KeyName == "white-list");
            Assert.Equal("true", result.First(prop => prop.KeyName == "allow-list").StringValue);
        }

        [Fact]
        public void ReconcilePropList_FollowsSchemaOrder() {
            List<Property> current = new() { new("level-name", "x"), new("server-port", "19132") };
            string[] keys = MinecraftFileUtilities.ReconcilePropList(current, Schema()).Select(prop => prop.KeyName).ToArray();
            Assert.Equal(new[] { "server-port", "allow-list", "level-name" }, keys);
        }
    }
}
