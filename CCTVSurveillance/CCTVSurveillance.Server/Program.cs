using System.Configuration;
using Common.Email;
using Common.Helper;
using Common.NVR;
using Common.SMS;
using DependencyResolution;
using DTO.DTOs.Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Services.Services.NVRServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;
using Twilio.TwiML.Voice;
using static System.Net.WebRequestMethods;

var builder = WebApplication.CreateBuilder(args);

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();

// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecific", policy =>
        policy.WithOrigins(allowedOrigins ?? new[] { "http://localhost:3000", "http://localhost:44353" })
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials());

});

// Add authentication services
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true, // ✅ Ensures token hasn't expired
            ValidateIssuerSigningKey = true, // ✅ Ensures token is signed correctly
            ValidAudience = builder.Configuration["Jwt:JwtAudience"],
            ValidIssuer = builder.Configuration["Jwt:JwtIssuer"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:JwtKey"]))
        };
    });

// Add authorization services
builder.Services.AddAuthorization();

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
// Configure Swagger to support authentication
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' followed by a space and your token."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });
});
builder.Services.AddCore(builder.Configuration);
//ADD THESE LINES - Force service registration:
var serviceProvider = builder.Services.BuildServiceProvider();
try
{
    var testService = serviceProvider.GetService<NVRAlertsService>();
    Console.WriteLine("NVRAlertsService CAN be resolved!");
}
catch (Exception ex)
{
    Console.WriteLine($"NVRAlertsService FAILED: {ex.Message}");
}

//  ADD This Line Right Here 
builder.Services.AddHostedService<NVRAlertsService>(); // ✅ ADD THIS LINE
// Bind NVR settings
builder.Services.Configure<NvrSettings>(builder.Configuration.GetSection("NVR"));
// Bind Email settings
builder.Services.Configure<EmailConfiguration>(builder.Configuration.GetSection("EmailConfiguration"));
// Bind SMSConfig section to SMSConfiguration class
builder.Services.Configure<SMSConfiguration>(builder.Configuration.GetSection("SMSConfig"));
// Bind AI detection settings
builder.Services.Configure<DetectionSettings>(builder.Configuration.GetSection("DetectionSettings"));
builder.Services.Configure<WebSettings>(builder.Configuration.GetSection("Web"));
// Bind jwt settings
builder.Services.Configure<JwtConfiguration>(builder.Configuration.GetSection("Jwt"));
// Add SignalR service
builder.Services.AddSignalR();

var app = builder.Build();


// Apply CORS policy
app.UseCors("AllowSpecific");
app.UseDefaultFiles();
app.UseStaticFiles();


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

app.MapFallbackToFile("/index.html");
// Map your SignalR Hub to the endpoint
app.MapHub<NotificationHub>("/notificationHub");

// Add this to force start service
app.Logger.LogInformation("TEST: Program.cs running");

app.Run();
