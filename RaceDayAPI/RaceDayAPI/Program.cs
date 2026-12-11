using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using RaceDayAPI.Data;
using RaceDay.API.Services;

var builder = WebApplication.CreateBuilder(args);

//Only add SQL Server if there is no running tests
if (!builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<RaceDayDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
            sqlServerOptionsAction: sqlOptions =>
            {
                //This enables transient error resiliency to handle momentary connection drops
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorNumbersToAdd: null);
            }));
}

//This is to add the cookie authentication services with relaxed local development policies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "RaceDayAuthCookie";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax; // Allows cookie to pass through local redirects and port hops
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // Supports local HTTP/HTTPS requests
    });

//This is to register the Azure Blob Storage service for handling event banner image uploads
builder.Services.AddScoped<BlobStorageService>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();
//This is to add Swagger documentation generator
builder.Services.AddSwaggerGen();

var app = builder.Build();

//This is to configure the HTTP request pipeline for development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "RaceDay API v1");
        c.RoutePrefix = string.Empty; //This opens Swagger directly at the root URL
    });
}

app.UseHttpsRedirection();

//This is to allow serving files from wwwroot/images
app.UseStaticFiles();

app.UseRouting();

//This must be before the UseAuthorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

//Reference List:

//Microsoft Learn. (2026) Overview of ASP.NET Core Authentication.
//[Online]. Available at: https://learn.microsoft.com/en-us/aspnet/core/security/authentication/ [Accessed: 14 October 2026]

//Microsoft Learn. (2026) ASP.NET Core web API documentation with Swagger / OpenAPI.
//[Online]. Available at: https://learn.microsoft.com/en-us/aspnet/core/tutorials/web-api-help-pages-using-swagger [Accessed: 14 October 2026]

//Swashbuckle.AspNetCore. (2026) GitHub Repository - Swagger for ASP.NET Core.
//[Online]. Available at: https://github.com/domaindrivendev/Swashbuckle.AspNetCore [Accessed: 14 October 2026]