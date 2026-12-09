
using System;
using System.Threading;
using System.Threading.Tasks;
using FootballServer.Network;

namespace FootballServer
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using CancellationTokenSource cts =
                new CancellationTokenSource();

            Console.CancelKeyPress += (sender, eventArgs) =>
            {
                eventArgs.Cancel = true;
                cts.Cancel();
            };

            UdpServer server = new UdpServer(47777);

            await server.StartAsync(cts.Token);
        }
    }
}
