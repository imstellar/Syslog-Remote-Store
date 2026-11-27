namespace Syslog_Remote_Store
{
  /// <summary>
  /// The TCP connection class, representing one socket listener - uses the Connection class a base to expand from.
  /// </summary>
  internal class TCPConnection : Connection
  {
    private TcpListener? _tcpListener;

    /// <summary>
    /// Child constructor - passes values to the parent constructor.
    /// All constructor logic necessary is in the Connection class.
    /// </summary>
    internal TCPConnection(IPAddress providedIP, int providedPort, string connectionType) : base(providedIP, providedPort, connectionType) { }

    /// <summary>
    /// Implements the logic which starts the asynchronous listener to receive logs via the network.
    /// </summary>
    /// <returns>The asynchronous task which represents the listening operation, needed for async methods.</returns>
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

    /// <summary>
    /// Asynchronously manages the received log data from a connected TCP client.
    /// </summary>
    /// <param name="client">The connected TCP client whose log data is received.</param>
    /// <returns>The task, necessary for async methods, it completes when the client disconnects or the task is cancelled.</returns>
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

    /// <summary>
    /// Provied the logic to stop the network socket and "dispose" of the class.
    /// </summary>
    public override void Dispose()
    {
      _cancellationTokenSource.Cancel();
      _tcpListener?.Stop();
    }
  }
}
