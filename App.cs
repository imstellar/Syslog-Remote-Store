global using Spectre.Console;
using System.Dynamic;
using System.Net;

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

          AnsiConsole.Live(view.rootLayout).Start(ctx =>
          {
            while (Menu.s_appRunning)
            {
              if (Console.KeyAvailable) ProcessInput(view, ctx);
              view.UpdateView();
              ctx.Refresh();
              Thread.Sleep(sleepMs);
            }
          });
          Console.Clear();
        }
      }
      AnsiConsole.MarkupLine($"Goodbye\n");
    }
    internal static void ProcessNewLog(string log, LiveView view)
    {
      string tmplog = Markup.Escape(log).Substring(0, log.Length + 1);
      switch (tmplog.Substring(1, 1))
      {
        case "0":
          tmplog = $"[{Menu.s_emergency_0}]{tmplog}[/]";
          break;
        case "1":
          tmplog = $"[{Menu.s_alert_1}]{tmplog}[/]";
          break;
        case "2":
          tmplog = $"[{Menu.s_critical_2}]{tmplog}[/]";
          break;
        case "3":
          tmplog = $"[{Menu.s_error_3}]{tmplog}[/]";
          break;
        case "4":
          tmplog = $"[{Menu.s_warning_4}]{tmplog}[/]";
          break;
        case "5":
          tmplog = $"[{Menu.s_notification_5}]{tmplog}[/]";
          break;
        case "6":
          tmplog = $"[{Menu.s_info_6}]{tmplog}[/]";
          break;
        case "7":
          tmplog = $"[{Menu.s_debug_7}]{tmplog}[/]";
          break;
      }
      s_recentLogs.Add(tmplog);
      while (s_recentLogs.Count() > 10)
      {
        s_recentLogs.RemoveAt(0);
        view.bottomTable.Rows.RemoveAt(0);
      }
      view.bottomTable.AddRow(s_recentLogs.Last());
    }
    private static void ProcessInput(LiveView view, LiveDisplayContext ctx)
    {
      string input = Console.ReadKey().Key.ToString();
      if (input == "Q")
      {
        Menu.s_appRunning = false;
        Menu.s_inMainMenu = true;
        ConnectionManager.DisposeConnections();

        // StartSaveProcess();
      }
      else if (input == "S") 
      {
        view.ChangeView(0, ctx);
      }
      else if (input == "R")
      {
        view.ChangeView(1, ctx);
      }
      else if (input == "B" && view.menuIndex != 0)  view.ChangeView(0, ctx); 
      else if (input == "C") ConnectionManager.ClearLogs(view);
      Console.Clear();
    }
    internal static void TriggerLogUpdate(Connection connection)
    {

    }
  }
}
