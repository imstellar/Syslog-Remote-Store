namespace Syslog_Remote_Store
{
  internal class LogEntry
  {
    internal long id;
    internal IPAddress source;
    internal Connection connection;
    internal string text;
    internal string radioName;

    /// <summary>
    /// Class constructor, initialises values when created based on the message and connection context.
    /// </summary>
    internal LogEntry(long id, IPAddress source, Connection connection, string text)
    {
      this.id = id;
      this.source = source;
      this.connection = connection;
      this.text = text;
      this.radioName = GetRadioName(text);
    }

    /// <summary>
    /// Gets the radio name of the log, only used in the Log Entry's constructor when created.
    /// </summary>
    /// <param name="text">Log message string.</param>
    /// <returns>The radio name for this log entry.</returns>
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
