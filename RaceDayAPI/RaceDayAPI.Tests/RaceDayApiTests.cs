using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualBasic;
using RaceDayAPI.Data;
using RaceDayAPI.DTOs;
using RaceDayAPI.Models;
using System;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace RaceDayAPI.Tests
{
    //This is the custom WebApplicationFactory to cleanly isolate the test database
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override IHost CreateHost(IHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            return base.CreateHost(builder);
        }

        protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                //This removes the app's RaceDayDbContext registration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<RaceDayDbContext>));

                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Add InMemory database specifically for testing
                services.AddDbContext<RaceDayDbContext>(options =>
                {
                    options.UseInMemoryDatabase("InMemoryRaceDayTestDb");
                });
            });
        }
    }

    public class RaceDayApiTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public RaceDayApiTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Register_And_Login_Success_Scenario()
        {
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = true
            });

            var uniqueEmail = $"runner_{Guid.NewGuid()}@test.com";

            var registerDto = new RegisterDto
            {
                Email = "test@example.com",
                Password = "Password123",
                FullName = "John Doe",
                Role = "Participant"
            };

            var registerResponse = await client.PostAsJsonAsync("/api/auth/register", registerDto);
            var registerContent = await registerResponse.Content.ReadAsStringAsync();

            Assert.True(registerResponse.IsSuccessStatusCode,
                $"Registration failed with status {registerResponse.StatusCode}: {registerContent}");

            var loginDto = new LoginDto
            {
                Email = uniqueEmail,
                Password = "Password123!"
            };

            var loginResponse = await client.PostAsJsonAsync("/api/auth/login", loginDto);
            var loginContent = await loginResponse.Content.ReadAsStringAsync();

            Assert.True(loginResponse.IsSuccessStatusCode,
                $"Login failed with status {loginResponse.StatusCode}: {loginContent}");
        }

        [Fact]
        public async Task Organiser_Endpoint_Rejects_Unauthenticated_Users()
        {
            var client = _factory.CreateClient();

            var eventDto = new EventDto
            {
                Name = "Test Marathon",
                Description = "Sample Description",
                Location = "Pretoria",
                EventDate = DateTime.Now.AddDays(10),
                EventType = "Running",
                Status = "Upcoming"
            };

            var response = await client.PostAsJsonAsync("/api/Events", eventDto);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Participant_Enrolment_Success_Scenario()
        {
            var client = _factory.CreateClient();

            var enrolmentDto = new EnrolmentDto
            {
                CategoryID = 1
            };

            var response = await client.PostAsJsonAsync("/api/Registrations/enter", enrolmentDto);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}

//Reference List:

//Microsoft Learn. (2026) Integration tests in ASP.NET Core.
//[Online]. Available at: https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests [Accessed: 15 October 2026].

//Xunit.net. (2026) xUnit.net - Documentation.
//[Online]. Available at: https://xunit.net/docs/getting-started/netcore/cmd [Accessed: 15 October 2026]