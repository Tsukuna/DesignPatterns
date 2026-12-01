using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using StrategyPattern.Interfaces;
using StrategyPattern.Providers;
using StrategyPattern.Services;

var builder = WebApplication.CreateBuilder(args);

// Initialize Firebase if configured
var firebaseKeyPath = builder.Configuration["Firebase:CredentialFilePath"];
if (!string.IsNullOrEmpty(firebaseKeyPath))
{
    var fullKeyPath = Path.Combine(builder.Environment.ContentRootPath, firebaseKeyPath);
    if (FirebaseApp.DefaultInstance == null && File.Exists(fullKeyPath))
    {
        FirebaseApp.Create(new AppOptions
        {
            Credential = GoogleCredential.FromFile(fullKeyPath)
        });
    }
}

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<INotificationProvider, EmailNotificationProvider>();
builder.Services.AddScoped<INotificationProvider, FirebaseNotificationProvider>();
builder.Services.AddScoped<INotificationService, NotificationService>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
