namespace Syslog_Remote_Store
{
  internal abstract class Connection : IDisposable
  {
    public List<string> messages;
    public IPAddress ipAddress;
    public int port;
    public string connectionType;
    internal Dictionary<(string radioName, int severity), int> offloadedCounts = new Dictionary<(string radioName, int severity), int>();
    protected CancellationTokenSource _cancellationTokenSource;
    internal Connection(IPAddress providedIP, int providedPort, string connectionType)
    {
      this.ipAddress = providedIP;
      this.port = providedPort;
      this.messages = new List<string>();
      this.connectionType = connectionType;
      this._cancellationTokenSource = new CancellationTokenSource();
    }
    internal abstract Task ListenAsync();
    protected virtual void LogData(string data, IPAddress source)
    {
      lock (messages) messages.Add(data);
      ConnectionManager.AddLog(this, source, data);

    }
    public abstract void Dispose();
  }
}