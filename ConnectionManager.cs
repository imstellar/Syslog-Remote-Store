using System.Collections.Concurrent;
using System.Net;

namespace Syslog_Remote_Store
{
  internal static class ConnectionManager
  {
    internal static ConcurrentQueue<string> s_logs = new ConcurrentQueue<string>();
    internal static int s_listeningPort = 514;
    internal static bool s_useTCP = true;
    internal static bool s_useUDP = true;
    internal static List<IPAddress> s_listeningIPs = new List<IPAddress> { IPAddress.Parse("127.0.0.1") };
    internal static List<Connection> s_connections = new List<Connection>();
    private static List<Task> s_activeListeners = new List<Task>();

    internal static void StartListeners()
    {
      InitialiseConnections();

      foreach (Connection connection in s_connections)
      {
        s_activeListeners.Add(connection.ListenAsync());
      }
    }

    internal static void InitialiseConnections()
    {
      foreach (IPAddress ip in s_listeningIPs)
      {
        if (s_useTCP) s_connections.Add(new TCPConnection(ip, s_listeningPort, "TCP"));
        if (s_useUDP) s_connections.Add(new UDPConnection(ip, s_listeningPort, "UDP"));
      }
    }
    internal static void DisposeConnections() { foreach (Connection connection in s_connections) connection.Dispose(); }
  }
}