using System.Collections.Concurrent;
using System.IO.Compression;
using System.Net.NetworkInformation;

namespace Syslog_Remote_Store
{
  /// <summary>
  /// The static class responsible for managing the networking and log saving part of the app.
  /// </summary>
  internal static class ConnectionManager
  {
    // Change constant values to modify how logs are saved
    // and how many can be kept in memory until they get
    // offloaded to the files (when saving is enabled)
    const int MAX_LOGS_IN_MEMORY = 200;
    const int LOGS_KEPT_IN_MEMORY = 50;
    const string EXPORT_TIME_FORMAT = "yyyyMMddHHmmsss";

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
    private static HashSet<string> s_radioNames = new HashSet<string>();
    private static string? s_exportDirectory;
    private static Dictionary<IPAddress, string> s_exportFiles = new Dictionary<IPAddress, string>();

    /// <summary>
    /// Starts each asynchronous listener based on selected IPs, Protocols and Port in the main menu.
    /// </summary>
    internal static void StartListeners()
    {
      lock (s_logHistory) { s_logHistory.Clear(); s_logs.Clear(); s_radioNames.Clear(); }
      App.s_recentLogs.Clear();

      s_exportFiles.Clear();
      s_exportDirectory = null;
      if (s_exportLogsOnExit)
      {
        s_exportDirectory = Path.Combine(Directory.GetCurrentDirectory(), $"export_{DateTime.Now.ToString(EXPORT_TIME_FORMAT)}");
        Directory.CreateDirectory(s_exportDirectory);
      }

      InitialiseConnections();
      foreach (Connection connection in s_connections) { s_activeListeners.Add(connection.ListenAsync()); }
    }

    /// <summary>
    /// Initialises each connection class based on set parameters.
    /// </summary>
    internal static void InitialiseConnections()
    {
      foreach (IPAddress ip in s_listeningIPs)
      {
        if (s_useTCP) s_connections.Add(new TCPConnection(ip, s_listeningPort, "TCP"));
        if (s_useUDP) s_connections.Add(new UDPConnection(ip, s_listeningPort, "UDP"));
      }
    }
    
    /// <summary>
    /// Iterates through and stops each listener.
    /// </summary>
    internal static void DisposeConnections()
    {
      foreach (Connection connection in s_connections)
      {
        connection.Dispose();
      }
      s_connections.Clear();
    }

    /// <summary>
    /// Gets all available IP addresses on the machine.
    /// </summary>
    /// <returns>An array of strings representing every available IP address.</returns>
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

    /// <summary>
    /// Processes a given log.
    /// </summary>
    /// <param name="connection">The listener class the log was received by.</param>
    /// <param name="source">IP address source.</param>
    /// <param name="text">Log message string</param>
    internal static void AddLog(Connection connection, IPAddress source, string text)
    {
      lock (s_logHistory)
      {
        LogEntry entry = new LogEntry(++s_lastLogId, source, connection, text);
        s_logHistory.Add(entry);
        s_logs.Enqueue(entry);
        s_radioNames.Add(entry.radioName);

        if (s_exportDirectory != null && s_logHistory.Count > MAX_LOGS_IN_MEMORY) OffloadLogs(LOGS_KEPT_IN_MEMORY);
      }
    }

    /// <summary>
    /// Gets each radio name based on received logs so far.
    /// </summary>
    /// <returns>Array of radio names.</returns>
    internal static string[] GetSources() { lock (s_logHistory) return [.. s_radioNames.OrderBy(name => name)]; }

    /// <summary>
    /// Clears every log that has been saved so far.
    /// Also clears other associated data like the radio names.
    /// </summary>
    /// <param name="view">Live view, clears its logs.</param>
    internal static void ClearLogs(LiveView view)
    {
      view._bottomTable.Rows.Clear();
      lock (s_logHistory)
      {
        if (s_exportDirectory != null) 
        {
          foreach (string file in Directory.EnumerateFiles(s_exportDirectory))
            File.Delete(file);
        }
        s_logHistory.Clear(); s_logs.Clear(); s_radioNames.Clear();
        foreach (Connection connection in s_connections) { connection.messages.Clear(); connection.offloadedCounts.Clear(); }
      }
      App.s_recentLogs.Clear();
    }

    /// <summary>
    /// Saves logs to their responsible radio text files if too many logs are present.
    /// Keeps memory usage from rising constantly by cutting out oldest logs periodically.
    /// </summary>
    /// <param name="keepCount">Maximum logs to keep saved in the app (should be set by LOGS_KEPT_IN_MEMORY constant value).</param>
    private static void OffloadLogs(int keepCount)
    {
      int offloadCount = s_logHistory.Count - keepCount;
      if (!(offloadCount <= 0))
      {
        List<LogEntry> offloaded = s_logHistory.GetRange(0, offloadCount);
        s_logHistory.RemoveRange(0, offloadCount);

        foreach (IGrouping<IPAddress, LogEntry> group in offloaded.GroupBy(entry => entry.source))
          File.AppendAllLines(GetExportFile(group.Key), group.Select(entry => entry.text.TrimEnd('\n')));
        foreach (IGrouping<Connection, LogEntry> group in offloaded.GroupBy(entry => entry.connection))
        {
          Connection connection = group.Key;
          lock (connection.messages) connection.messages.RemoveRange(0, Math.Min(group.Count(), connection.messages.Count));
          foreach (LogEntry entry in group)
          {
            (string, int) key = (entry.radioName, App.GetSeverity(entry.text));
            connection.offloadedCounts[key] = connection.offloadedCounts.GetValueOrDefault(key) + 1;
          }
        }
      }
      else return;
    }

    /// <summary>
    /// Formats the filename used for exporting to text files for received logs.
    /// </summary>
    /// <param name="source">IP address of a connection.</param>
    /// <returns>File name to export logs to.</returns>
    private static string GetExportFile(IPAddress source)
    {
      if (!s_exportFiles.TryGetValue(source, out string? path))
      {
        string fileName = $"{source.ToString().Replace(':', '-')}_{DateTime.Now.ToString(EXPORT_TIME_FORMAT)}.txt";
        path = Path.Combine(s_exportDirectory!, fileName);
        s_exportFiles[source] = path;
      }
      return path;
    }

    /// <summary>
    /// Checks wether any logs are present.
    /// </summary>
    /// <returns>If there are any logs to be exported.</returns>
    internal static bool HasLogsToExport() { lock (s_logHistory) return s_logHistory.Count > 0 || s_exportFiles.Count > 0; }

    /// <summary>
    /// Zips every log text file into a specified zip file.
    /// </summary>
    /// <param name="zipName">May be null, zip file name to pack logs into.</param>
    /// <returns>The zip file path.</returns>
    internal static string? ExportLogs(string? zipName)
    {
      string? zipPath = null;
      if (s_exportDirectory != null) 
      {
        lock (s_logHistory) OffloadLogs(0);
        if (zipName != null)
        {
          zipPath = Path.Combine(Directory.GetCurrentDirectory(), zipName);
          ZipFile.CreateFromDirectory(s_exportDirectory, zipPath);
        }

        Directory.Delete(s_exportDirectory, true);
        s_exportDirectory = null;
        s_exportFiles.Clear();
      }

      return zipPath;
    }
  }
}
