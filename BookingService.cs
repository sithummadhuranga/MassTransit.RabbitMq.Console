using MassTransit;
using MassTransit.RabbitMq.Console;

public class BookingService
{
    private readonly IPublishEndpoint _publishEndpoint;

    public BookingService(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public async Task BookFlightAsync()
    {
        for(int i = 0; i < 1000; i++)
        {
            await _publishEndpoint.Publish(new FlightBookedEvent(
            Guid.NewGuid(),
            $"Passenger {i}",
            $"{i}A",
            DateTime.UtcNow
            ));
        }
    }
}