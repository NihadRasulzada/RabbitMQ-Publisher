using RabbitMQ.Client;
using System.Text;

ConnectionFactory factory = new ConnectionFactory();
factory.Uri = new("amqps://ktizktzx:J6wQ4qAj9mq9_5OIMrYZ0QuqI6sdX510@ostrich.lmq.cloudamqp.com/ktizktzx");

using IConnection connection = await factory.CreateConnectionAsync();
using IChannel channel = await connection.CreateChannelAsync();

await channel.QueueDeclareAsync(queue: "example-queue", exclusive: false);

byte[] bytes = Encoding.UTF8.GetBytes("Hello World!");

await channel.BasicPublishAsync(exchange: "", routingKey: "example-queue", body: bytes);

Console.ReadLine();