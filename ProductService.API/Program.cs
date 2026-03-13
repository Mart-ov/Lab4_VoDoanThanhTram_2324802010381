using Messaging.Common.Options;
using Messaging.Common.Extensions;
using ProductService.Contracts.Messaging;
using ProductService.Application.Messaging;
using ProductService.Infrastructure.Messaging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Đăng ký RabbitMqOptions với Options pattern
builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection("RabbitMq"));
var mq = builder.Configuration.GetSection("RabbitMq").Get<RabbitMqOptions>()!;
builder.Services.AddRabbitMq(mq.HostName, mq.UserName, mq.Password, mq.VirtualHost);

// Đăng ký handler xử lý sự kiện OrderPlacedEvent
builder.Services.AddScoped<IOrderPlacedHandler, OrderPlacedHandler>();

// Đăng ký consumer chạy nền để lắng nghe RabbitMQ
builder.Services.AddHostedService<OrderPlacedConsumer>();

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
