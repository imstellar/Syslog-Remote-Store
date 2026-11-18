namespace Syslog_Remote_Store
{
  internal class LogEntry
  {
    internal long id;
    internal IPAddress source;
    internal Connection connection;
    internal string text;
    internal string radioName;

    internal LogEntry(long id, IPAddress source, Connection connection, string text)
    {
      this.id = id;
      this.source = source;
      this.connection = connection;
      this.text = text;
      this.radioName = GetRadioName(text);
    }
    private static string GetRadioName(string text)
    {
      string returnValue = "Unknown";
      int start = text.IndexOf('<');
      if (start >= 0)
      {
        string[] fields = text.Substring(start).Split(' ', 5);
        if (
          fields.Length >= 3 &&
          fields[2].Trim() != "" &&
          fields[2].Trim() != "-"
        ) returnValue = fields[2].Trim();
        else if (
          fields.Length >= 4 &&
          fields[3].Trim() != "" &&
          fields[3].Trim() != "-"
        ) returnValue = fields[3].Trim();
      }
      return returnValue;
    }
  }
}
