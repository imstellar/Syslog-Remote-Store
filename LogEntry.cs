namespace Syslog_Remote_Store
{
  internal class LogEntry
  {
    internal long id;
    internal IPAddress source;
    internal Connection connection;
    internal string text;

    internal LogEntry(long id, IPAddress source, Connection connection, string text)
    {
      this.id = id;
      this.source = source;
      this.connection = connection;
      this.text = text;
    }
  }
}