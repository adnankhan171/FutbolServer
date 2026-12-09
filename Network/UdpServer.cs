using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FootballServer.Network
{
    public class UdpServer
    {
        private readonly int _port;
        private UdpClient? _udpClient;

        public UdpServer(int port = 47777)
        {
            _port = port;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _udpClient = new UdpClient(
                new IPEndPoint(IPAddress.Any, _port)
            );

            Console.WriteLine("==================================");
            Console.WriteLine("     FOOTBALL UDP SERVER");
            Console.WriteLine("==================================");
            Console.WriteLine($"Listening on UDP port: {_port}");
            Console.WriteLine("Waiting for player packets...\n");

            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    UdpReceiveResult result =
                        await _udpClient.ReceiveAsync(cancellationToken);

                    ProcessPacket(result.Buffer, result.RemoteEndPoint);
                }
            }
            catch (OperationCanceledException)
            {
                // Server is shutting down.
            }
            catch (ObjectDisposedException)
            {
                // UDP socket was closed.
            }
            finally
            {
                _udpClient?.Dispose();
                _udpClient = null;

                Console.WriteLine("\nUDP server stopped.");
            }
        }

        private void ProcessPacket(
            byte[] data,
            IPEndPoint remoteEndPoint)
        {
            string message = Encoding.UTF8.GetString(data);

            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Received from: {remoteEndPoint}");
            Console.WriteLine($"Raw message:   {message}");

            string[] parts = message.Split(',');

            if (parts.Length == 0)
                return;

            switch (parts[0])
            {
                case "PlayerLoc":
                    HandlePlayerPosition(parts);
                    break;

                case "BallLoc":
                    HandleBallPosition(parts);
                    break;

                case "TeamStat":
                    HandleTeamStatus(parts);
                    break;

                case "ToHostHello":
                    Console.WriteLine("Player is searching for host.");
                    break;

                case "ToHostIAm":
                    Console.WriteLine("Player is registering with host.");
                    break;

                case "HostIs":
                    Console.WriteLine("Host announcement received.");
                    break;

                case "PlayersStat":
                    Console.WriteLine("Player lobby information received.");
                    break;

                case "StartLobby":
                    Console.WriteLine("Lobby start message received.");
                    break;

                case "ResetPID":
                    Console.WriteLine("Player ID reset message received.");
                    break;

                default:
                    Console.WriteLine(
                        $"Unknown message type: {parts[0]}"
                    );
                    break;
            }
        }

        private void HandlePlayerPosition(string[] parts)
        {
            if (parts.Length < 4)
            {
                Console.WriteLine("Invalid PlayerLoc packet.");
                return;
            }

            string nickname = parts[1];

            if (!float.TryParse(
                parts[2],
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out float x))
            {
                Console.WriteLine("Invalid player X coordinate.");
                return;
            }

            if (!float.TryParse(
                parts[3],
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out float y))
            {
                Console.WriteLine("Invalid player Y coordinate.");
                return;
            }

            Console.WriteLine("PLAYER POSITION UPDATE");
            Console.WriteLine($"Player: {nickname}");
            Console.WriteLine($"X:      {x}");
            Console.WriteLine($"Y:      {y}");
        }

        private void HandleBallPosition(string[] parts)
        {
            if (parts.Length < 4)
            {
                Console.WriteLine("Invalid BallLoc packet.");
                return;
            }

            string owner = parts[1];

            if (!float.TryParse(
                parts[2],
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out float x))
            {
                Console.WriteLine("Invalid ball X coordinate.");
                return;
            }

            if (!float.TryParse(
                parts[3],
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out float y))
            {
                Console.WriteLine("Invalid ball Y coordinate.");
                return;
            }

            Console.WriteLine("BALL POSITION UPDATE");
            Console.WriteLine($"Owner:  {owner}");
            Console.WriteLine($"X:      {x}");
            Console.WriteLine($"Y:      {y}");
        }
                                                               
        private void HandleTeamStatus(string[] parts)
        {
            if (parts.Length < 3)
            {
                Console.WriteLine("Invalid TeamStat packet.");
                return;
            }

            Console.WriteLine("TEAM UPDATE");
            Console.WriteLine($"Player: {parts[1]}");
            Console.WriteLine($"Team:   {parts[2]}");
        }
    }
}
