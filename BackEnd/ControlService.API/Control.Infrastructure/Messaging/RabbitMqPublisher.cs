using Control.Application.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Control.Infrastructure.Messaging
{
    public class RabbitMqPublisher : IMessagePublisher
    {

        private readonly IChannel _chanel;

        public RabbitMqPublisher(IConnection connection)
        {
            _chanel = connection.CreateChannelAsync().GetAwaiter().GetResult();
            _chanel.ExchangeDeclareAsync(
                    exchange: "carga.exchange",
                    type: ExchangeType.Topic,
                    durable: true

                );

        }

        public async Task PublishAsync(string routingKey, object message)
        {
            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
            await  _chanel.BasicPublishAsync(exchange:"carga.exchange",routingKey: routingKey, body:body);
        }
    }
}
