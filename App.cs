global using Spectre.Console;
using System.Net.Quic;
using System.Net.Sockets;

namespace Syslog_Remote_Store
{
  // Spectre.Console .NET library is required to run this project
  // If you encounter errors building the app run:
  // dotnet add package Spectre.Console
  // from your terminal the "Developer PowerShell, found in View > Terminal

  internal static class App
  {
    private static List<string> s_recentLogs = new List<string>();
    static void Main()
    {
      while (!Menu.s_isQuitting)
      {
        if (Menu.s_inMainMenu) Menu.RunMainMenu();
        else Menu.NavigateMenus();

        if (Menu.s_appRunning)
        {
          ConnectionManager.StartListeners();

          int menuIndex = 0;
          Markup hint = new Markup("(F) Filter | (Q) Main Menu | (C) Clear Logs");
          Table topTable = new Table()
            .Expand()
            .AddColumn("Protocol")
            .AddColumn("IP Address")
            .AddColumn("IP Version")
            .AddColumn("Port")
            .AddColumn("Messages");
          Table bottomTable = new Table()
            .Expand()
            .AddColumn("Received messages");
          Rows rootLayout = new Rows(hint, topTable, bottomTable);

          AnsiConsole.Live(rootLayout).Start(ctx =>
          {
            while (Menu.s_appRunning)
            {
              if (Console.KeyAvailable) ProcessInput(ctx);
              else
              {
                topTable.Rows.Clear();
                switch (menuIndex)
                {
                  case 1:
                    foreach (Connection connection in ConnectionManager.s_connections)
                    {
                      topTable.AddRow(
                        connection.connectionType,
                        connection.ipAddress.ToString(),
                        connection.ipAddress.AddressFamily == AddressFamily.InterNetworkV6 ? "[blue]IPv6[/]" : "[green]IPv4[/]",
                        connection.port.ToString(),
                        connection.messages.Count.ToString()
                      );
                    }
                    if (ConnectionManager.s_logs.TryDequeue(out string? log)) ProcessNewLog(log);

                    break;
                }
                

              }
              ctx.Refresh();
            }
          });

          Console.Clear();
        }
      }

      if (Menu.s_isQuitting) AnsiConsole.MarkupLine($"Goodbye\n");
    }

    private static void ProcessNewLog(string log)
    {
      string tmplog = Markup.Escape(log).Substring(0, log.Length + 1);
      switch (tmplog.Substring(1, 1))
      {
        case "0":
          // TODO: get more info about severity
          tmplog = $"[Cyan]{tmplog}[/]";
          break;
        case "1":
          tmplog = $"[{Menu.s_debug_7}]{tmplog}[/]";
          break;
        case "2":
          tmplog = $"[{Menu.s_info_6}]{tmplog}[/]";
          break;
        case "3":
          tmplog = $"[{Menu.s_warning_4}]{tmplog}[/]";
          break;
        case "4":
          tmplog = $"[{Menu.s_error_3}]{tmplog}[/]";
          break;
      }
      s_recentLogs.Add(tmplog);
    }

    private static void ProcessInput(LiveDisplayContext ctx)
    {
      string input = Console.ReadKey().Key.ToString();
      if (input == "Q")
      {
        Menu.s_appRunning = false;
        Menu.s_inMainMenu = true;
        ConnectionManager.DisposeConnections();
      }
      else if (input == "F") return;
      else if (input == "C") return;
    }
  }
}
