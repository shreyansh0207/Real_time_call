using BackendSupportPortal.Data;
using BackendSupportPortal.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Configuration.GetConnectionString("DefaultConnection");

// PostgreSQL via NeonDB connection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Allow CORS (for frontend connection)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:3000") // <-- frontend port
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});


var app = builder.Build();

// Middleware pipeline
app.UseCors();
app.UseRouting();
app.UseAuthorization();
app.MapControllers();
app.MapHub<CallHub>("/callHub"); // SignalR route
app.UseSwagger();
app.UseSwaggerUI();

app.Run();
