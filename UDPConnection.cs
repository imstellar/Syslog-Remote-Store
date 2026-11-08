using System.Net;
using System.Net.Sockets;
using System.Text;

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
          LogData(data);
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
