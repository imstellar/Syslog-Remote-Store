namespace Syslog_Remote_Store
{
  /// <summary>
  /// The UDP connection class, representing one socket listener - uses the Connection class a base to expand from.
  /// </summary>
  internal class UDPConnection : Connection
  {
    private UdpClient? _udpListener;

    /// <summary>
    /// Child constructor - passes values to the parent constructor.
    /// All constructor logic necessary is in the Connection class.
    /// </summary>
    internal UDPConnection(IPAddress providedIP, int providedPort, string connectionType) : base(providedIP, providedPort, connectionType) { }

    /// <summary>
    /// Implements the logic which starts asynchronously listening for received logs.
    /// </summary>
    /// <returns>The asynchronous task which represents the listening operation, needed for async methods.</returns>
    internal override async Task ListenAsync()
    {
      IPEndPoint endpoint = new IPEndPoint(ipAddress, port);
      _udpListener = new UdpClient(endpoint);

      try
      {
        while (!_cancellationTokenSource.Token.IsCancellationRequested)
        {
          UdpReceiveResult receivedData = await _udpListener.ReceiveAsync(_cancellationTokenSource.Token);
          string data = Encoding.UTF8.GetString(receivedData.Buffer);
          data = App.EnsureFormatting(data);
          LogData(data, receivedData.RemoteEndPoint.Address);
        }
      }
      catch (OperationCanceledException) { return; }
    }

    /// <summary>
    /// Provied the logic to stop the network socket and "dispose" of the class.
    /// </summary>
    public override void Dispose()
    {
      _cancellationTokenSource.Cancel();
      _udpListener?.Dispose();
    }
  }
}