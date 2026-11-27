namespace Syslog_Remote_Store
{
  /// <summary>
  /// Abstract class with shared logic and structure used by TCPConnection and UDPConnection
  /// Uses IDisposable only for when ending connections - may be unnecesary.
  /// </summary>
  internal abstract class Connection : IDisposable
  {
    public List<string> messages;
    public IPAddress ipAddress;
    public int port;
    public string connectionType;
    internal Dictionary<(string radioName, int severity), int> offloadedCounts = new Dictionary<(string radioName, int severity), int>();
    protected CancellationTokenSource _cancellationTokenSource;

    /// <summary>
    /// Class constructor used to initialise base values and connection info.
    /// </summary>
    internal Connection(IPAddress providedIP, int providedPort, string connectionType)
    {
      this.ipAddress = providedIP;
      this.port = providedPort;
      this.messages = new List<string>();
      this.connectionType = connectionType;
      this._cancellationTokenSource = new CancellationTokenSource();
    }

    /// <summary>
    /// Abstract asynchronous class, listening logic loop should be placed here.
    /// </summary>
    /// <returns>The asynchronous task which represents the listening operation, needed for async methods.</returns>
    internal abstract Task ListenAsync();

    /// <summary>
    /// Saves the received log, must be called or received data will not be saved.
    /// </summary>
    /// <param name="data">The received log string</param>
    /// <param name="source">IP address to save with the log</param>
    protected virtual void LogData(string data, IPAddress source)
    {
      lock (messages) messages.Add(data);
      ConnectionManager.AddLog(this, source, data);
    }

    /// <summary>
    /// A self explanatory abstract method, it needs to include the logic to stop the network socket and "dispose" of the class.
    /// </summary>
    public abstract void Dispose();
  }
}