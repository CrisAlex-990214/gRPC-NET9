using Grpc.Net.Client;
using gRPC_Server;

namespace gRPC_Client
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;

        public Worker(ILogger<Worker> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var channel = GrpcChannel.ForAddress("https://localhost:7235");
                var client = new Order.OrderClient(channel);

                var response = await client.PlaceOrderAsync(
                    new OrderRequest { ProductId = new Random().Next(1, 5), Quantity = 4 });

                _logger.LogInformation("Order placed with order id: {id}", response.OrderId);

                await Task.Delay(2000, stoppingToken);
            }
        }
    }
}
