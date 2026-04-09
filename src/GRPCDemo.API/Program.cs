using GRPCDemo.SDK;
using Microsoft.AspNetCore.Mvc;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddGrpcClient();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();
    app.UseSwagger();
    app.UseSwaggerUI();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", async ([FromServices] IGreeterGrpcService grpcService, CancellationToken catellationToken) =>
{
    var result = await grpcService.SayHelloAsync("GRPC", catellationToken);

    Console.WriteLine($"GRPC Service Result: {result}");

    
    return new { Message = result };
});

app.Run();