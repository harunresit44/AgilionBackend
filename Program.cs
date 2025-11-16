
using Microsoft.EntityFrameworkCore;
using AgilionBackend.Data;
using AgilionBackend.Services.Interfaces;
using AgilionBackend.Services.Implementations;
using AgilionBackend.Endpoints;
using System.Diagnostics;
using AgilionBackend.Hubs;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<IParticipantService, ParticipantService>();
builder.Services.AddScoped<IRoundService, RoundService>();
builder.Services.AddEndpointsApiExplorer(); // Minimal API için gerekli
builder.Services.AddSwaggerGen();           // Swagger UI ve OpenAPI tanımı
builder.Services.AddHostedService<RoomCleanupService>();
builder.Services.AddSignalR();



var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();            // Swagger JSON endpoint’i
    app.UseSwaggerUI();          // Swagger UI (tarayıcıda açılır)
}

app.MapRoundEndpoints();
app.MapRoomEndpoints();
app.MapParticipantEndpoints();
app.MapHub<RoomHub>("/hubs/room"); // ✅ Hub route


app.Run();
