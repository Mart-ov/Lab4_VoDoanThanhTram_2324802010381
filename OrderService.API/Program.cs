using Messaging.Common.Options;
using OrderService.Contracts.Messaging;
using OrderService.Infrastructure.Messaging;
using Messaging.Common.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection("RabbitMq"));

// Lấy RabbitMqOptions trực tiếp từ appsettings.json
var mq = builder.Configuration.GetSection("RabbitMq").Get<RabbitMqOptions>()!;

// Đăng ký RabbitMQ connection/channel với DI container
builder.Services.AddRabbitMq(mq.HostName, mq.UserName, mq.Password, mq.VirtualHost);

// Đăng ký publisher
builder.Services.AddSingleton<IOrderEventPublisher, RabbitMqOrderEventPublisher>();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
