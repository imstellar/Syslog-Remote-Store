namespace Syslog_Remote_Store
{
  internal class LiveView
  {
    internal int _menuIndex = 0;
    internal string? _pendingMenu;
    internal Markup _hint;
    internal Table _topTable;
    internal Table _bottomTable;
    internal Rows _rootLayout;

    public LiveView()
    {
      App.s_filteredAddress = null;
      App.s_filteredSeverities.Clear();
      _hint = new Markup(NewHintText());
      _topTable = new Table()
        .Expand()
        .AddColumn("Protocol", col => col.Width(10))
        .AddColumn("IP Address")
        .AddColumn("IP Version")
        .AddColumn("Port")
        .AddColumn("Messages");
      _bottomTable = new Table()
        .Expand()
        .AddColumn("Received messages");
      _rootLayout = new Rows(_hint, _topTable, _bottomTable);
      _menuIndex = 0;
    }
    private string NewHintText()
    {
      string keys = _menuIndex == 0
        ? "(S) Filter by severity | (R) Filter by radio | (Q) Main Menu | (C) Clear Logs"
        : "(S) Filter by severity | (R) Change radio | (B) Unfiltered view | (Q) Main Menu | (C) Clear All Logs";

      string radio = App.s_filteredAddress == null ? "all radios" : $"radio {App.s_filteredAddress}";
      string severity = App.s_filteredSeverities.Count == 0
        ? "all severities"
        : string.Join(", ", App.s_filteredSeverities.OrderBy(s => s).Select(s => App.s_severityNames[s]));

      return $"{keys}\n[grey]Showing: {radio} | {severity}[/]";
    }
    internal void ChangeView(int newIndex, LiveDisplayContext? ctx = null)
    {
      _menuIndex = newIndex;
      _hint = new Markup(NewHintText());
      _rootLayout = new Rows(_hint, _topTable, _bottomTable);
      App.RebuildRecentLogs(this);
      ctx?.UpdateTarget(_rootLayout);
    }
    internal void ReturnView(LiveDisplayContext? ctx = null)
    {
      App.s_filteredAddress = null;
      App.s_filteredSeverities.Clear();
      ChangeView(0, ctx);
    }
    private static int CountMessages(Connection connection)
    {
      if (App.s_filteredAddress == null && App.s_filteredSeverities.Count == 0) return connection.messages.Count;
      lock (ConnectionManager.s_logHistory)
      {
        return ConnectionManager.s_logHistory.Count(entry => entry.connection == connection && App.MatchesFilter(entry));
      }
    }
    internal void UpdateView()
    {
      _topTable.Rows.Clear();
      foreach (Connection connection in ConnectionManager.s_connections)
      {
        _topTable.AddRow(
          connection.connectionType,
          connection.ipAddress.ToString(),
          connection.ipAddress.AddressFamily == AddressFamily.InterNetworkV6 ? "[blue]IPv6[/]" : "[green]IPv4[/]",
          connection.port.ToString(),
          CountMessages(connection).ToString()
        );
        if (ConnectionManager.s_logs.TryDequeue(out LogEntry? log)) App.ProcessNewLog(log, this);
      }
    }
  }
}
