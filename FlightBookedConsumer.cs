using MassTransit;
using MassTransit.RabbitMq.Console;

public class FlightBookedConsumer : IConsumer<FlightBookedEvent>
{
    public async Task Consume(ConsumeContext<FlightBookedEvent> context)
    {
        var flightBookedEvent = context.Message;
        Console.WriteLine($"Consumed Message: {flightBookedEvent.BookingId}, {flightBookedEvent.PassengerName}, {flightBookedEvent.SeatNumber}, {flightBookedEvent.BookingDate}");
    }
}
