using FocusTracker.Application.Contracts;
using FocusTracker.Application.MappingProfile;
using FocusTracker.Application.Services;
using FocusTracker.Common.Options;
using FocusTracker.Domain.Data;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;
using static FocusTracker.Application.MappingProfile.FocusSessionMappingProfile;

var builder = WebApplication.CreateBuilder(args);

// Get database connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");


// Add services to the container.
// Register EF Core
builder.Services.AddDbContextPool<FocusTrackerDbContext>(options =>
{
    options.UseSqlServer(connectionString);

    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging();
        options.EnableDetailedErrors();
    }
    //options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
});


// Register ASP.NET Core Identity
builder.Services
    .AddIdentityApiEndpoints<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<FocusTrackerDbContext>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddControllers().AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter())); 

builder.Services.AddOpenApi();

builder.Services.AddAutoMapper(cfg => { }, typeof(TaskItemMappingProfile).Assembly);
//builder.Services.AddAutoMapper(cfg => { }, typeof(FocusSessionMappingProfile).Assembly);
//builder.Services.AddAutoMapper(cfg => { }, typeof(UserProgressMappingProfile).Assembly);
//builder.Services.AddAutoMapper(cfg => { }, typeof(BlueprrintMappingProfile).Assembly);


#region register services
builder.Services.AddScoped<ITaskItemService, TaskItemService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IFocusSessionService, FocusSessionService>();
builder.Services.AddScoped<IUserProgressService, UserProgressService>();
builder.Services.AddScoped<IBlueprintService, BlueprintService>();
builder.Services.AddScoped<IBuiltItemService, BuiltItemService>();
builder.Services.AddHttpClient<IWeatherService, WeatherService>();

#endregion

#region Auth
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>() ?? new JwtSettings();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).
AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer, //in settings.json
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key ?? string.Empty)),
        ClockSkew = TimeSpan.Zero //Default is 5
    };
});
builder.Services.AddAuthorization();
#endregion

builder.Services.AddHealthChecks()
        .AddCheck("self", () => HealthCheckResult.Healthy("Application is running"),
            tags: ["api"])
        .AddDbContextCheck<FocusTrackerDbContext>(
            name: "database",
            failureStatus: HealthStatus.Unhealthy,
            tags: ["db", "sql"]);

builder.Services.AddHealthChecksUI(setup =>
{
    setup.SetEvaluationTimeInSeconds(10);
    setup.MaximumHistoryEntriesPerEndpoint(50);
    setup.AddHealthCheckEndpoint("FocusTracker API", "/healthz");
}).AddInMemoryStorage();


//CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AllowReactApp");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapHealthChecks("/healthz", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.MapHealthChecksUI(options =>
{
    options.UIPath = "/healthchecks-ui";
    options.ApiPath = "/healthchecks-api";
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
