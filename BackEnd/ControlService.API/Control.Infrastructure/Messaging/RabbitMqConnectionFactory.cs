using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace Control.Infrastructure.Messaging
{
    public static class RabbitMqConnectionFactory
    {
        public static async Task<IConnection> Create(RabbitMqSettings settings)
        {
            var factory = new ConnectionFactory
            {
                HostName = settings.Host,
                UserName = settings.Username,
                Password = settings.Password,
                Port = settings.Port
            };
            return await factory.CreateConnectionAsync();
        }
    }
}
