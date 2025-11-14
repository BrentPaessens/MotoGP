using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using MotoGP.API.DBContexts;
using MotoGP.API.Services;
using MotoGP.API.Strategies;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Auth0 
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = "https://dev-5v0hp78o1zs6u11h.us.auth0.com";
        options.Audience = "https://localhost:7043";
    });

// Database
builder.Services.AddDbContext<MotoGPContext>(DbContextOptions =>
    DbContextOptions.UseSqlServer(
        builder.Configuration["ConnectionStrings:MotoGPDBConnectionString"].Replace(@"\\", @"\")));


// Mailservice code
//if (builder.Environment.IsDevelopment())
//    builder.Services.AddSingleton<IMailService, LocalMailService>();
//else
//    builder.Services.AddSingleton<IMailService, CloudMailService>();


builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.ReferenceHandler =
    System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles)
     .AddNewtonsoftJson();

// register repositories
builder.Services.AddScoped<IRaceDurationCalculator, DistanceBasedCalculator>();
builder.Services.AddScoped<IRiderRepository, RiderRepository>();
builder.Services.AddScoped <ITeamRepository, TeamRepository>();
builder.Services.AddScoped<ICountryRepository, CountryRepository>();
builder.Services.AddScoped<IRaceRepository, RaceRepository>();
builder.Services.AddScoped<ITicketRepository, TicketRepository>();



builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS Policy
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
        builder.WithOrigins("http://localhost:5173")
               .AllowAnyHeader()
               .AllowAnyMethod());
});


// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .WriteTo.File("logs/motoGP.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

// Use Serilog for logging
//builder.Host.UseSerilog();

var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() 
    || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();
