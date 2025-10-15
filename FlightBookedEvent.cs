using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MassTransit.RabbitMq.Console
{
    public record FlightBookedEvent(Guid BookingId, string PassengerName, string SeatNumber, DateTime BookingDate);

}
