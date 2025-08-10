using Client.Model;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Text.Json;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")    
    .Build();

// read configuration
var clientConfig = config.GetRequiredSection("Settings").Get<ClientConfig>() ?? 
    throw new Exception("Error in config file!");


var url = $"http{(clientConfig.TlsEnabled ? "s": string.Empty)}://{clientConfig.ServerHost}:{clientConfig.ServerPort}/api/v1/ParseMessage";

// open file
var fileStream = new FileStream(clientConfig.InputPath, FileMode.Open);
using var client = new HttpClient();
using var reader = new StreamReader(fileStream);

var str = reader.ReadLine();
while (str != null)
{
    try
    {
        var jsonDocument = JsonDocument.Parse(str);

        var content = new StringContent(str, Encoding.UTF8, "application/json");
        await client.PostAsync(url, content);
    }
    catch (Exception)
    {
        Console.Error.WriteLine(str);
    }

    str = reader.ReadLine();
}    	
