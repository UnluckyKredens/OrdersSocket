using MassTransit;
using Microsoft.AspNetCore.SignalR;
using OrdersNotifications.Consumers.Orders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<CreateOrderConsumer>();
    x.UsingRabbitMq((c, x) =>
    {
        x.Host("localhost", "/", h =>
        {
            h.Username("Kredens");
            h.Password("Kredens");
        });

        x.ReceiveEndpoint("create-order-queue", e =>
        {
            e.Consumer<CreateOrderConsumer>(c);
        });
    });
});
builder.Services.AddSignalR();

builder.Services.AddCors(c => { });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseHttpsRedirection();

app.UseCors(c => c
            .AllowAnyMethod()
            .AllowAnyHeader()
            .SetIsOriginAllowed(origin => true)
            .AllowCredentials()
            );

app.UseAuthorization();

app.MapHub<OrdersHub>("/hubs/orders");

app.MapControllers();

app.Run();
public class OrdersHub : Hub
{
}