using Messaging.Common.Options;
using Messaging.Common.Extensions;
using NotificationService.Contracts.Messaging;
using NotificationService.Application.Messaging;
using NotificationService.Infrastructure.Messaging.Consumers;
using NotificationService.Contracts.Interfaces;
using NotificationService.Infrastructure.BackgroundJobs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Bind RabbitMQ config
builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection("RabbitMq"));
var mq = builder.Configuration.GetSection("RabbitMq").Get<RabbitMqOptions>()!;

// Register RabbitMQ channel
builder.Services.AddRabbitMq(mq.HostName, mq.UserName, mq.Password, mq.VirtualHost);

// Register handler
builder.Services.AddScoped<IOrderPlacedHandler, OrderPlacedHandler>();

// Register consumer
builder.Services.AddHostedService<OrderPlacedConsumer>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
// Register Application service
builder.Services.AddScoped<INotificationProcessor, NotificationService.Application.Services.NotificationService>();

// Register Background Worker
builder.Services.AddHostedService<NotificationWorker>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
