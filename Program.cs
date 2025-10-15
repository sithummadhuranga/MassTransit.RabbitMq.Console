using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        services.AddTransient<BookingService>();

        // Configure MassTransit
        services.AddMassTransit(config =>
        {
            config.AddConsumer<FlightBookedConsumer>();

            config.UsingRabbitMq((ct, cfg) =>
            {
                cfg.Host("amqp://guest:guest@localhost:5672");
                cfg.ReceiveEndpoint("flight-booked-event", c =>
                {
                    c.ConfigureConsumer<FlightBookedConsumer>(ct);
                });
            });
        });
    })
    .Build();

await host.StartAsync();

var bookingService = host.Services.GetRequiredService<BookingService>();
await bookingService.BookFlightAsync();

Console.ReadLine();