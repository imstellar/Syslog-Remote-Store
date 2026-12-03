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

    /// <summary>
    /// Class constructor, initialises default layout.
    /// </summary>
    public LiveView()
    {
      App.s_filteredRadio = null;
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

    /// <summary>
    /// Updates the static elements in the active live view.
    /// </summary>
    /// <returns>Current filter information</returns>
    private string NewHintText()
    {
      string keys = _menuIndex == 0
        ? "(S) Filter by severity | (R) Filter by radio | (Q) Main Menu | (C) Clear Logs"
        : "(S) Filter by severity | (R) Change radio | (B) Unfiltered view | (Q) Main Menu | (C) Clear All Logs";

      string radio = App.s_filteredRadio == null ? "all radios" : $"radio {Markup.Escape(App.s_filteredRadio)}";
      string severity = App.s_filteredSeverities.Count == 0
        ? "all severities"
        : string.Join(", ", App.s_filteredSeverities.OrderBy(s => s).Select(s => App.s_severityNames[s]));

      return $"{keys}\n[grey]Showing: {radio} | {severity}[/]";
    }

    /// <summary>
    /// Called when changing the active filtered view to update logs in the console.
    /// </summary>
    /// <param name="newIndex">The new view's index value</param>
    /// <param name="ctx">May be null (will not update the console immediately), Live view instance</param>
    internal void ChangeView(int newIndex, LiveDisplayContext? ctx = null)
    {
      _menuIndex = newIndex;
      _hint = new Markup(NewHintText());
      _rootLayout = new Rows(_hint, _topTable, _bottomTable);
      App.RebuildRecentLogs(this);
      ctx?.UpdateTarget(_rootLayout);
    }

    /// <summary>
    /// Returns the live display to the unfiltered view.
    /// </summary>
    /// <param name="ctx">May be null (will not update the console immediately), Live view instance</param>
    internal void ReturnView(LiveDisplayContext? ctx = null)
    {
      App.s_filteredRadio = null;
      App.s_filteredSeverities.Clear();
      ChangeView(0, ctx);
    }

    /// <summary>
    /// Counts how many logs have been received based on active filters.
    /// </summary>
    /// <param name="connection">The listener class with the logs to be counted for.</param>
    /// <returns>Log count.</returns>
    private static int CountMessages(Connection connection)
    {
      int returnValue;
      lock (ConnectionManager.s_logHistory)
      {
        if (App.s_filteredRadio == null && App.s_filteredSeverities.Count == 0)
        {
          returnValue = connection.messages.Count + connection.offloadedCounts.Values.Sum();
        }
        else
        {
          int inMemory = ConnectionManager.s_logHistory.Count(entry => entry.connection == connection && App.MatchesFilter(entry));
          int offloaded = connection.offloadedCounts.Where(count => App.MatchesFilter(count.Key.radioName, count.Key.severity)).Sum(count => count.Value);
          returnValue = inMemory + offloaded;
        }
      }
      return returnValue;
    }

    /// <summary>
    /// Updates the the live view content.
    /// </summary>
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
