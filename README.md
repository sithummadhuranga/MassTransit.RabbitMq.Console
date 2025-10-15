# MassTransit RabbitMQ Console Example

This project demonstrates a simple MassTransit integration with RabbitMQ in a .NET 8 console application. It publishes and consumes `FlightBookedEvent` messages.

## Features

- Publishes 1000 `FlightBookedEvent` messages to RabbitMQ.
- Consumes messages using MassTransit consumer.
- Uses .NET 8 and C# 12.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [RabbitMQ](https://www.rabbitmq.com/download.html) running locally (`amqp://guest:guest@localhost:5672`)

## Getting Started

1. **Clone the repository:**
```
   git clone <your-repo-url>
   cd MassTransit.RabbitMq.Console
```

2. **Restore dependencies:**
```
   dotnet restore
```

3. **Run the application:**
```
   dotnet run
```

## Project Structure

- `Program.cs` – Application entry point and MassTransit configuration.
- `BookingService.cs` – Publishes flight booking events.
- `FlightBookedConsumer.cs` – Consumes flight booking events.
- `FlightBookedEvent.cs` – Event contract.

## License

This project is licensed under the MIT License.# MassTransit RabbitMQ Console Example

This project demonstrates a simple MassTransit integration with RabbitMQ in a .NET 8 console application. It publishes and consumes `FlightBookedEvent` messages.

## Features

- Publishes 1000 `FlightBookedEvent` messages to RabbitMQ.
- Consumes messages using MassTransit consumer.
- Uses .NET 8 and C# 12.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [RabbitMQ](https://www.rabbitmq.com/download.html) running locally (`amqp://guest:guest@localhost:5672`)

## Getting Started

1. **Clone the repository:**
```
   git clone <your-repo-url>
   cd MassTransit.RabbitMq.Console
```

2. **Restore dependencies:**
```
   dotnet restore
```

3. **Run the application:**
```
   dotnet run
```

## Project Structure

- `Program.cs` – Application entry point and MassTransit configuration.
- `BookingService.cs` – Publishes flight booking events.
- `FlightBookedConsumer.cs` – Consumes flight booking events.
- `FlightBookedEvent.cs` – Event contract.

## License

This project is licensed under the MIT License.