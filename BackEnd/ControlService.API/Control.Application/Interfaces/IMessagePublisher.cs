using System;
using System.Collections.Generic;
using System.Text;

namespace Control.Application.Interfaces
{
    public interface IMessagePublisher
    {
        Task PublishAsync(string routingKey, object message);
    }
}
