using Microsoft.EntityFrameworkCore;
using StockTrackerAPI.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContextPool<StockTrackerContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("StockTrackerDb")));
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularDev", policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();
app.UseCors("AngularDev");   // must come before UseAuthorization / MapControllers

if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "FT")
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.MapControllers();
app.Run();