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

  internal static class App
  {
    const int MAX_FRAMERATE = 60;
    internal static List<string> s_recentLogs = new List<string>();
    internal static IPAddress? s_filteredAddress;
    internal static HashSet<int> s_filteredSeverities = new HashSet<int>();
    internal static readonly string[] s_severityNames = { "Emergency", "Alert", "Critical", "Error", "Warning", "Notification", "Info", "Debug" };
    internal static long s_lastShownLogId = 0;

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
        }
      }
      AnsiConsole.MarkupLine($"Goodbye\n");
    }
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
    internal static string FormatLog(string log)
    {
      string tmplog = Markup.Escape(log).Substring(0, log.Length + 1);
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
    internal static int GetSeverity(string log)
    {
      int returnValue = -1;
      if (log.Length > 1 && log[1] >= '0' && log[1] <= '7') returnValue = log[1] - '0';
      return returnValue;
    }
    internal static bool MatchesFilter(LogEntry logEntry)
    {
      bool returnValue = false;
      if (s_filteredAddress != null && !logEntry.source.Equals(s_filteredAddress) ||
        (s_filteredSeverities.Count > 0 && !s_filteredSeverities.Contains(GetSeverity(logEntry.text)))
      ) returnValue = false;
      else returnValue = true;
      return returnValue;
    }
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
    private static void HandleFilterMenu(LiveView view)
    {
      string? menu = view._pendingMenu;
      view._pendingMenu = null;
      bool inFilteredView = view._menuIndex != 0;
      bool returnToUnfiltered;

      if (menu == "severity")
      {
        string target = s_filteredAddress == null ? "the live feed" : $"radio {s_filteredAddress}";
        returnToUnfiltered = Menu.SeveritySelection(target, inFilteredView);
      }
      else returnToUnfiltered = Menu.RadioSelection(inFilteredView);

      if (returnToUnfiltered) view.ReturnView();
      else view.ChangeView(s_filteredAddress == null ? 0 : 1);
    }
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
  }
}