using LearningPlus.API.BusinessLogic;
using LearningPlus.API.BusinessLogic.Interfaces;
using LearningPlus.API.Data;
using LearningPlus.API.DataAccess;
using LearningPlus.API.DataAccess.Interfaces;
using LearningPlus.API.Filters;
using LearningPlus.API.ModelBinder;
using LearningPlus.API.Models;
using LearningPlus.API.RouteConstraints;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Serilog.Events;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .MinimumLevel.Debug()
        .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
        .MinimumLevel.Override("System", LogEventLevel.Warning)
        .Enrich.FromLogContext()
        .Enrich.WithMachineName()
        .Enrich.WithProcessId()
        .Enrich.WithThreadId()
        .WriteTo.Console()
        .WriteTo.File("Logs/log-.txt");
});


// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.Filters.Add<GlobalExceptionFilters>();

    options.Filters.Add<CustomActionFilter>();
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ELearningPlusDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddScoped<IAuthDAL, AuthDAL>(); // Register AuthDAL as a scoped service for IAuthDAL
builder.Services.AddScoped<IAuthBL, AuthBL>(); // Register AuthBL as a scoped service for IAuthBL
builder.Services.AddScoped<IPasswordHasher<MstUser>, PasswordHasher<MstUser>>();// Register PasswordHasher for MstUser
builder.Services.AddTransient<CommaSeparatedStringListModelBinder>(); // Register the custom model binder
builder.Services.Configure<RouteOptions>(options =>
{
    options.ConstraintMap["categoryCodeLength"] = typeof(CourseCategoryCodeConstraint);
}); // Register the custom route constraint
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]!)),
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["JwtSettings:Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero // Optional: Set clock skew to zero for immediate expiration
    };
    });
    
var app = builder.Build();


app.UseSerilogRequestLogging(); // Enable Serilog request logging

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
try
{
    Log.Information("Starting LearningPlus API");
    app.Run();
}
catch (Exception ex)
{

    Log.Fatal(ex, "Application terminated unexpectedly"); // fatal error
}
finally
{
    Log.CloseAndFlush();// Ensure that all logs are flushed before the application exits
}

