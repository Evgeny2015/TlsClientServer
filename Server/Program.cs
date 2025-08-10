using Server.Model;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var config = builder.Configuration.GetSection("Config").Get<ServerConfig>();
if (config == null)
{
    throw new Exception("Config error!");
}

builder.Services.AddSingleton(config);

builder.Host.UseSystemd();

builder.WebHost.ConfigureKestrel((context, serverOption) => {            
    serverOption.Listen(IPAddress.Parse(config.ListenAddr), config.ListenPort, options => {
        if (config.TlsEnabled)
        {
            options.UseHttps(config.TlsCrt, "");
        }
    });
});

var app = builder.Build();

app.UseAuthorization();

app.MapControllers();

app.Run();
