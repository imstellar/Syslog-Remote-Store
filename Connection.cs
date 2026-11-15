namespace Syslog_Remote_Store
{
  internal abstract class Connection : IDisposable
  {
    public List<string> messages;
    public IPAddress ipAddress;
    public int port;
    public string connectionType;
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
      // Not needed i think App.TriggerLogUpdate(this);
    }
    public abstract void Dispose();
  }
}