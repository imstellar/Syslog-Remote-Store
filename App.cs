global using Spectre.Console;
global using System.Net;
global using System.Net.Sockets;
global using System.Text;

namespace Syslog_Remote_Store
{
  // Spectre.Console .NET library is required to run this project
  // If you encounter errors building the app run:
  // dotnet add package Spectre.Console
  // inside your terminal Developer PowerShell, found in View > Terminal

  /// <summary>
  /// App Class contains general app logic including the entry main static method.
  /// </summary>
  internal static class App
  {
    const int MAX_FRAMERATE = 60;
    internal static List<string> s_recentLogs = new List<string>();
    internal static string? s_filteredRadio;
    internal static HashSet<int> s_filteredSeverities = new HashSet<int>();
    internal static readonly string[] s_severityNames = { "Emergency", "Alert", "Critical", "Error", "Warning", "Notification", "Info", "Debug" };
    internal static long s_lastShownLogId = 0;

    /// <summary>
    /// Main program loop and entry point.
    /// </summary>
    static void Main()
    {
      while (!Menu.s_isQuitting)
      {
        if (Menu.s_inMainMenu) Menu.RunMainMenu();
        else Menu.NavigateMenus();

        if (Menu.s_appRunning)
        {
          ConnectionManager.StartListeners();
          LiveView view = new LiveView();
          int sleepMs = 1000 / MAX_FRAMERATE;

          while (Menu.s_appRunning)
          {
            AnsiConsole.Live(view._rootLayout).Start(ctx =>
            {
              while (Menu.s_appRunning && view._pendingMenu == null)
              {
                if (Console.KeyAvailable) ProcessInput(view, ctx);
                view.UpdateView();
                ctx.Refresh();
                Thread.Sleep(sleepMs);
              }
            });
            Console.Clear();

            if (view._pendingMenu != null) HandleFilterMenu(view);
          }

          // Saves the remaining logs and compresses them, only if enabled in options
          if (ConnectionManager.s_exportLogsOnExit) Menu.RunExportLogs();
        }
      }
      AnsiConsole.MarkupLine($"Goodbye\n");
    }

    /// <summary>
    /// If a new log is available it is updated by this method.
    /// </summary>
    /// <param name="entry">LogEntry class instance - the received log</param>
    /// <param name="view">LiveView class instance - controls Spectre.Console's live view and its functionality</param>
    internal static void ProcessNewLog(LogEntry entry, LiveView view)
    {
      if (!(entry.id <= s_lastShownLogId))
      {
        s_lastShownLogId = entry.id;
        if (MatchesFilter(entry))
        {
          s_recentLogs.Add(FormatLog(entry.text));
          while (s_recentLogs.Count() > 10)
          {
            s_recentLogs.RemoveAt(0);
            view._bottomTable.Rows.RemoveAt(0);
          }
          view._bottomTable.AddRow(s_recentLogs.Last());
        }
      }
    }

    /// <summary>
    /// Formats a received log before it is used for any console output.
    /// </summary>
    /// <param name="log">The received log string</param>
    /// <returns>Formatted log with severity colouring</returns>
    internal static string FormatLog(string log)
    {
      string tmplog = Markup.Escape(log);
      tmplog = tmplog.TrimEnd('\n');
      switch (GetSeverity(log))
      {
        case 0:
          tmplog = $"[{Menu.s_emergency_0}]{tmplog}[/]";
          break;
        case 1:
          tmplog = $"[{Menu.s_alert_1}]{tmplog}[/]";
          break;
        case 2:
          tmplog = $"[{Menu.s_critical_2}]{tmplog}[/]";
          break;
        case 3:
          tmplog = $"[{Menu.s_error_3}]{tmplog}[/]";
          break;
        case 4:
          tmplog = $"[{Menu.s_warning_4}]{tmplog}[/]";
          break;
        case 5:
          tmplog = $"[{Menu.s_notification_5}]{tmplog}[/]";
          break;
        case 6:
          tmplog = $"[{Menu.s_info_6}]{tmplog}[/]";
          break;
        case 7:
          tmplog = $"[{Menu.s_debug_7}]{tmplog}[/]";
          break;
      }
      return tmplog;
    }

    /// <summary>
    /// Finds the severity value based on RFC 5424 section 6.2.1.
    /// </summary>
    /// <param name="log">The received log text</param>
    /// <returns>Severity value</returns>
    internal static int GetSeverity(string log)
    {
      int returnValue = -1;
      int start = log.IndexOf('<');
      int end = start >= 0 ? log.IndexOf('>', start) : -1;
      if (end > start + 1 && int.TryParse(log.Substring(start + 1, end - start - 1), out int pri) && pri >= 0 && pri <= 191) returnValue = pri % 8;
      return returnValue;
    }

    /// <summary>
    /// Passes in the log entry's radio name and severity to the filter check.
    /// </summary>
    /// <param name="logEntry">A log entry instance</param>
    /// <returns>If the filtered entry matches the current filter</returns>
    internal static bool MatchesFilter(LogEntry logEntry) { return MatchesFilter(logEntry.radioName, GetSeverity(logEntry.text)); }

    /// <summary>
    /// Checks the specified radio name and severity to determine whether the log should be displayed.
    /// </summary>
    /// <param name="radioName">A radio's name following the Syslog message protocol</param>
    /// <param name="severity">The severity value of the message</param>
    /// <returns>If the filtered entry matches the current filter</returns>
    internal static bool MatchesFilter(string radioName, int severity)
    {
      bool returnValue = false;
      if (s_filteredRadio != null && radioName != s_filteredRadio ||
        (s_filteredSeverities.Count > 0 && !s_filteredSeverities.Contains(severity))
      ) returnValue = false;
      else returnValue = true;
      return returnValue;
    }

    /// <summary>
    /// Rebuilds the live view's logs based on the current filter parameters.
    /// </summary>
    /// <param name="view">The active live view class instance</param>
    internal static void RebuildRecentLogs(LiveView view)
    {
      List<LogEntry> snapshot;
      lock (ConnectionManager.s_logHistory) snapshot = ConnectionManager.s_logHistory.ToList();

      s_recentLogs.Clear();
      view._bottomTable.Rows.Clear();
      if (snapshot.Count > 0) s_lastShownLogId = Math.Max(s_lastShownLogId, snapshot.Last().id);

      foreach (LogEntry entry in snapshot.Where(e => MatchesFilter(e)).TakeLast(10))
      {
        s_recentLogs.Add(FormatLog(entry.text));
        view._bottomTable.AddRow(s_recentLogs.Last());
      }
    }

    /// <summary>
    /// Manages filter menu logic while inside the live view loop.
    /// </summary>
    /// <param name="view">The active live view class instance</param>
    private static void HandleFilterMenu(LiveView view)
    {
      string? menu = view._pendingMenu;
      view._pendingMenu = null;
      bool inFilteredView = view._menuIndex != 0;
      bool returnToUnfiltered;

      if (menu == "severity")
      {
        string target = s_filteredRadio == null ? "the live feed" : $"radio {Markup.Escape(s_filteredRadio)}";
        returnToUnfiltered = Menu.SeveritySelection(target, inFilteredView);
      }
      else returnToUnfiltered = Menu.RadioSelection(inFilteredView);

      if (returnToUnfiltered) view.ReturnView();
      else view.ChangeView(s_filteredRadio == null ? 0 : 1);
    }

    /// <summary>
    /// Processes user inputs while the live view is running.
    /// </summary>
    /// <param name="view">The active live view class instance</param>
    /// <param name="ctx">Live display context</param>
    private static void ProcessInput(LiveView view, LiveDisplayContext ctx)
    {
      string input = Console.ReadKey().Key.ToString();
      if (input == "Q")
      {
        Menu.s_appRunning = false;
        Menu.s_inMainMenu = true;
        ConnectionManager.DisposeConnections();
      }
      else if (input == "S") view._pendingMenu = "severity";
      else if (input == "R") view._pendingMenu = "radio";
      else if (input == "B" && view._menuIndex != 0) view.ReturnView(ctx);
      else if (input == "C") ConnectionManager.ClearLogs(view);
      Console.Clear();
    }

    /// <summary>
    /// Simple check to ensure each log has a new line at the end for consistency.
    /// </summary>
    /// <param name="message">Message string to modify</param>
    /// <returns>The filtered message with an added new line if necessary</returns>
    internal static string EnsureFormatting(string message)
    {
      string newData = message;

      if (!message.EndsWith("\n")) message += "\n";

      return newData;
    }
  }
}