using DummyAPI.Repositories;
using DummyAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<IDataRepository, DataRepository>();
builder.Services.AddScoped<IDataService, DataService>();

var app = builder.Build();

app.MapControllers();

app.Run();