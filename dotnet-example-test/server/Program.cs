using ProjectServer.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<TasksService>();
builder.Services.AddControllers();
builder.Services.AddCors(o => o.AddPolicy("AllowAll", b => b.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors("AllowAll");
app.MapControllers();
app.Run();