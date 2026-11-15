using System.Collections.Concurrent;
using System.Net.NetworkInformation;

namespace Syslog_Remote_Store
{
  internal static class ConnectionManager
  {
    internal static ConcurrentQueue<LogEntry> s_logs = new ConcurrentQueue<LogEntry>();
    internal static List<LogEntry> s_logHistory = new List<LogEntry>();
    private static long s_lastLogId = 0;
    internal static int s_listeningPort = 514;
    internal static bool s_useTCP = true;
    internal static bool s_useUDP = true;
    internal static List<IPAddress> s_listeningIPs = new List<IPAddress> { IPAddress.Parse("127.0.0.1") };
    internal static List<Connection> s_connections = new List<Connection>();
    private static List<Task> s_activeListeners = new List<Task>();
    internal static bool s_exportLogsOnExit = true;

    internal static void StartListeners()
    {
      lock (s_logHistory) { s_logHistory.Clear(); s_logs.Clear(); }
      App.s_recentLogs.Clear();

      InitialiseConnections();
      foreach (Connection connection in s_connections) { s_activeListeners.Add(connection.ListenAsync()); }
    }
    internal static void InitialiseConnections()
    {
      foreach (IPAddress ip in s_listeningIPs)
      {
        if (s_useTCP) s_connections.Add(new TCPConnection(ip, s_listeningPort, "TCP"));
        if (s_useUDP) s_connections.Add(new UDPConnection(ip, s_listeningPort, "UDP"));
      }
    }
    internal static void DisposeConnections()
    {
      foreach (Connection connection in s_connections)
      {
        connection.Dispose();
      }
      s_connections.Clear();
    }
    internal static string[] GetAddresses()
    {
      NetworkInterface[] interfaces = NetworkInterface.GetAllNetworkInterfaces();
      List<string> addresses = new List<string>();

      foreach (NetworkInterface item in interfaces)
      {
        IPInterfaceProperties properties = item.GetIPProperties();
        foreach (UnicastIPAddressInformation ip in properties.UnicastAddresses)
        {
          addresses.Add(ip.Address.ToString());
        }
      }
      return addresses.ToArray();
    }
    internal static void AddLog(Connection connection, IPAddress source, string text)
    {
      lock (s_logHistory)
      {
        LogEntry entry = new LogEntry(++s_lastLogId, source, connection, text);
        s_logHistory.Add(entry);
        s_logs.Enqueue(entry);
      }
    }
    internal static string[] GetSources() { lock (s_logHistory) return [.. s_logHistory.Select(entry => entry.source.ToString()).Distinct()]; }
    internal static void ClearLogs(LiveView view)
    {
      view._bottomTable.Rows.Clear();
      lock (s_logHistory) { s_logHistory.Clear(); s_logs.Clear(); }
      App.s_recentLogs.Clear();
      foreach (Connection connection in s_connections) { connection.messages.Clear(); }
    }
  }
}