using System;
using System.Collections.Generic;
using System.Text;

namespace Control.Infrastructure.Messaging
{
    public class RabbitMqSettings
    {
        public string Host { get; set; } = default!;
        public int Port { get; set; } = 15672;
        public string Username { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string Exchange { get; set; } = "carga.exchange";
    }
}
