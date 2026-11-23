namespace Syslog_Remote_Store
{
  internal class UDPConnection : Connection
  {
    private UdpClient? _udpListener;
    internal UDPConnection(IPAddress providedIP, int providedPort, string connectionType) : base(providedIP, providedPort, connectionType) { }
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
    public override void Dispose()
    {
      _cancellationTokenSource.Cancel();
      _udpListener?.Dispose();
    }
  }
}