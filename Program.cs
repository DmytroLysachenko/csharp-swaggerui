using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyApiClientNamespace;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.Urls.Add("http://localhost:5000");

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1"));
app.MapControllers();

await app.StartAsync();

var httpClient = new HttpClient();
var client = new MyApiClient("http://localhost:5000", httpClient);

var user = await client.UserAsync(1);
Console.WriteLine($"Fetched User: {user}");

await app.WaitForShutdownAsync();
