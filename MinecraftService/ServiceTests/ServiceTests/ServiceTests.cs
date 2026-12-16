using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MinecraftService.Service;
using MinecraftService.Service.Core;
using MinecraftService.Service.Core.Interfaces;
using MinecraftService.Shared.SerializeModels;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using Xunit;

namespace MMS_Tests.ServiceTests {
    public class ServiceTests {
        public class TestFixture : IDisposable {

            public IHost Host;
            public MmsService MinecraftService;
            public JsonSerializerSettings SerializerSettings = new() { TypeNameHandling = TypeNameHandling.All };

            public TestFixture() {
                Host = Program.CreateHostBuilder(new string[] { }).Build();
                MinecraftService = Host.Services.GetRequiredService<MmsService>();
            }

            public async Task StartFixture() {
                await Task.Run(() => {
                    if (MinecraftService.Start(null)) {
                        while (MinecraftService != null && MinecraftService.GetServiceStatus().ServiceStatus != ServiceStatus.Started) {
                            Task.Delay(100).Wait();
                        }
                    }
                });
            }

            public void Dispose() {
                if (MinecraftService.Stop(null)) {
                    while (MinecraftService != null && MinecraftService.GetServiceStatus().ServiceStatus != ServiceStatus.Stopped) {
                        Task.Delay(100).Wait();
                    }
                }
            }
        }

        // Starts the real service. Needs network access to Mojang and calls Environment.Exit on init failure, so it is excluded from the unit run.
        [Trait("Category", "Integration")]
        public class RunningServiceTests : IClassFixture<TestFixture> {
            readonly TestFixture _testFixture;

            public RunningServiceTests() {
                _testFixture = new();
            }

            [Fact]
            public async Task Verify_Service_Startup() {
                Assert.Equal(ServiceStatus.Stopped, _testFixture.MinecraftService.GetServiceStatus().ServiceStatus);
                await _testFixture.StartFixture();
                Assert.Equal(ServiceStatus.Started, _testFixture.MinecraftService.GetServiceStatus().ServiceStatus);
            }

            [Fact]
            public void Verify_Service_Stop() {
                Assert.Equal(ServiceStatus.Started, _testFixture.MinecraftService.GetServiceStatus().ServiceStatus);
                _testFixture.Dispose();
                Assert.Equal(ServiceStatus.Stopped, _testFixture.MinecraftService.GetServiceStatus().ServiceStatus);
            }
        }
    }
}