using Task.Services;
using Task.Services;
using Task.Effects;
using ILogger = Task.Services.ILogger;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();


builder.Services.AddSingleton<ILogger, ConsoleLogger>();

builder.Services.AddSingleton<Plugin>(sp =>
{
    var logger = sp.GetRequiredService<ILogger>();
    var pluginManager = new Plugin(logger);

  
    pluginManager.Register(new Resize(logger));
    pluginManager.Register(new Blur(logger));
    pluginManager.Register(new Grayscale(logger));

    return pluginManager;
});


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
