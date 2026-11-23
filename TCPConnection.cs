namespace Syslog_Remote_Store
{
  internal class TCPConnection : Connection
  {
    private TcpListener? _tcpListener;
    internal TCPConnection(IPAddress providedIP, int providedPort, string connectionType) : base(providedIP, providedPort, connectionType) { }
    internal override async Task ListenAsync()
    {
      _tcpListener = new TcpListener(ipAddress, port);
      _tcpListener.Start();

      try
      {
        while (!_cancellationTokenSource.Token.IsCancellationRequested)
        {
          TcpClient client = await _tcpListener.AcceptTcpClientAsync(_cancellationTokenSource.Token);
          _ = HandleClientAsync(client);
        }
      }
      catch (OperationCanceledException) { return; }
    }
    private async Task HandleClientAsync(TcpClient client)
    {
      IPAddress source = (client.Client.RemoteEndPoint as IPEndPoint)?.Address ?? IPAddress.None;

      using (client)
      using (NetworkStream stream = client.GetStream())
      {
        byte[] buffer = new byte[1024];
        int bytesRead;

        try
        {
          while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, _cancellationTokenSource.Token)) != 0)
          {
            string data = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            data = App.EnsureFormatting(data);
            LogData(data, source);
          }
        }
        catch (OperationCanceledException) { return; }
      }
    }
    public override void Dispose()
    {
      _cancellationTokenSource.Cancel();
      _tcpListener?.Stop();
    }
  }
}
