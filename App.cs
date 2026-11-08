global using Spectre.Console;
using System.Net.Sockets;

namespace Syslog_Remote_Store
{
  // Spectre.Console .NET library is required to run this project
  // If you encounter errors building the app run:
  // dotnet add package Spectre.Console
  // from your terminal the "Developer PowerShell, found in View > Terminal

  internal static class App
  {
    internal static string s_configFilePath = "./config.txt";
    private static List<string> s_recentLogs = new List<string>();
    static async Task Main()
    {
      while (!Menu.s_appRunning && !Menu.s_isQuitting)
      {
        if (Menu.s_inMainMenu) Menu.RunMainMenu();
        else Menu.NavigateMenus();
      }

      if (Menu.s_appRunning && !Menu.s_isQuitting)
      {
        AnsiConsole.MarkupLine($"[Yellow]Starting listener(s)[/]\n");
        ConnectionManager.StartListeners();
        Console.Clear();
      }

      Markup hint = new Markup("TODO: add hint");
      Table connectionOverview = new Table()
        .Expand()
        .AddColumn("Protocol")
        .AddColumn("IP Address")
        .AddColumn("IP Version")
        .AddColumn("Port")
        .AddColumn("Messages");
      Table messageOverview = new Table()
        .Expand()
        .AddColumn("Received messages");
      Rows rootLayout = new Rows(hint, connectionOverview, messageOverview);

      if (Menu.s_appRunning && !Menu.s_isQuitting) {
        AnsiConsole.Live(rootLayout).Start(ctx =>
        {
          while (Menu.s_appRunning && !Menu.s_isQuitting)
          {
            if (InputAvailable()) ProcessInput();
            else TickApp();

            connectionOverview.Rows.Clear();
            foreach (Connection connection in ConnectionManager.s_connections)
            {
              connectionOverview.AddRow(
                  connection.connectionType,
                  connection.ipAddress.ToString(),
                  connection.ipAddress.AddressFamily == AddressFamily.InterNetworkV6 ? "[blue]IPv6[/]" : "[green]IPv4[/]",
                  connection.port.ToString(),
                  connection.messages.Count.ToString()
              );
            }

            if (ConnectionManager.s_logs.TryDequeue(out string? newLog))
            {
              s_recentLogs.Add(Markup.Escape(newLog).Substring(0, newLog.Length+1));
              while (s_recentLogs.Count() > 10)
              {
                s_recentLogs.RemoveAt(0);
                messageOverview.Rows.RemoveAt(0);
              }
              messageOverview.AddRow(s_recentLogs.Last());
            }
            Thread.Sleep(50);
            ctx.Refresh();
          }
        });
      }

      if (Menu.s_isQuitting) AnsiConsole.MarkupLine($"Goodbye\n");
    }

    private static void TickApp()
    {

    }
    private static bool InputAvailable()
    {
      // Check if the user pressed a key, return true if they did 

      return false;
    }
    private static void ProcessInput()
    {
      // Process the user's input
      // Provide a way for the user to return to main menu
    }
    internal static void ReceivedNewMessage(string message)
    {
      // Process received data and display it
    }
  }
}
