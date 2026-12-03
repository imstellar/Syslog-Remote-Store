namespace Syslog_Remote_Store
{
  internal static class Menu
  {
    internal static bool s_inMainMenu = true;
    internal static string? s_nextMenu;
    internal static string? s_prevMenu;
    internal static bool s_appRunning = false;
    internal static bool s_isQuitting = false;

    private static string? s_colourReturnResult = "";

    internal static Color s_emergency_0 = Color.RosyBrown;
    internal static Color s_alert_1 = Color.RosyBrown;
    internal static Color s_critical_2 = Color.RosyBrown;
    internal static Color s_error_3 = Color.Red;
    internal static Color s_warning_4 = Color.Yellow;
    internal static Color s_notification_5 = Color.RosyBrown;
    internal static Color s_info_6 = Color.White;
    internal static Color s_debug_7 = Color.Green;

    /// <summary>
    /// Handles the main menu functionality.
    /// </summary>
    internal static void RunMainMenu()
    {
      AnsiConsole.MarkupLine($"./ [DarkOrange]Syslog remote store[/] > [Yellow]main[/]\n");

      s_nextMenu = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
          .Title("[White]Select an option[/]")
          .WrapAround(true)
          .AddChoices(
            "Start app",
            "Options",
            "Quit"
          ));

      Console.Clear();
      s_inMainMenu = false;
      s_prevMenu = "Main Menu";
    }

    /// <summary>
    /// Directs the user to the next menu.
    /// </summary>
    internal static void NavigateMenus()
    {
      while (s_nextMenu != "")
      {
        switch (s_nextMenu)
        {
          // Basic menu(s) & functionality
          case "Main Menu":
            s_inMainMenu = true;
            s_nextMenu = "";
            break;
          case "Quit":
            s_isQuitting = true;
            s_nextMenu = "";
            break;
          case "Start app":
            s_appRunning = true;
            s_nextMenu = "";
            break;
          case "Return to previous menu":
            s_nextMenu = s_prevMenu;
            break;
          // Option menu(s)
          case "Options":
            RunOptions();
            break;
          case "Syslog message severity colour scheme":
            RunChangeColourScheme();
            break;
          case "Change listening protocol":
            RunChangeListeningProtocol();
            break;
          case "Change listening address(-es)":
            RunChangeListeningAddress();
            break;
          case "Change listening port":
            RunChangeListeningPort();
            break;
          case "Export logs when exiting":
            RunLogSavingOptions();
            break;
        }
      }
    }

    /// <summary>
    /// Handles the settings menu functionality.
    /// </summary>
    internal static void RunOptions()
    {
      AnsiConsole.MarkupLine($"./ [DarkOrange]Syslog remote store[/] > [Yellow]main[/] > [Yellow]options[/]\n");
      s_prevMenu = "Main Menu";
      s_nextMenu = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
          .Title("[White]Select an option[/]")
          .WrapAround(true)
          .AddChoices(
            "Return to previous menu",
            "Syslog message severity colour scheme",
            "Change listening protocol",
            "Change listening address(-es)",
            "Change listening port",
            "Export logs when exiting"
          ));

      Console.Clear();
    }

    /// <summary>
    /// Handles the IP listening address settings menu.
    /// </summary>
    internal static void RunChangeListeningAddress()
    {
      AnsiConsole.MarkupLine($"./ [DarkOrange]Syslog remote store[/] > [Yellow]main[/] > [Yellow]options[/] > [Yellow]listening address[/]\n");

      string[] ips = ConnectionManager.GetAddresses();
      List<string> choices = AnsiConsole.Prompt(
        new MultiSelectionPrompt<string>()
          .Title("[White]Select from available addresses to listen on[/]")
          .WrapAround()
          .AddChoices(ips)
        );
      ConnectionManager.s_listeningIPs = new List<IPAddress>();
      foreach (string choice in choices)
      {
        IPAddress.TryParse(choice, out IPAddress ip);
        ConnectionManager.s_listeningIPs.Add(ip);
      }

      s_nextMenu = "Options";
      Console.Clear();
    }

    /// <summary>
    /// Handles the listening protocol settings menu.
    /// </summary>
    internal static void RunChangeListeningProtocol()
    {
      AnsiConsole.MarkupLine($"./ [DarkOrange]Syslog remote store[/] > [Yellow]main[/] > [Yellow]options[/] > [Yellow]listening protocol[/]\n");

      List<string> choices = AnsiConsole.Prompt(
        new MultiSelectionPrompt<string>()
          .Title("[White]Select from available protocols to listen on[/]")
          .WrapAround()
          .AddChoices("TCP", "UDP")
        );

      ConnectionManager.s_useTCP = false;
      ConnectionManager.s_useUDP = false;

      foreach (string choice in choices)
      {
        if (choice == "UDP") ConnectionManager.s_useUDP = true;
        if (choice == "TCP") ConnectionManager.s_useTCP = true;
      }

      s_nextMenu = "Options";
      Console.Clear();
    }

    /// <summary>
    /// Handles the severity colour scheme settings menu.
    /// </summary>
    internal static void RunChangeColourScheme()
    {
      AnsiConsole.MarkupLine($"./ [DarkOrange]Syslog remote store[/] > [Yellow]main[/] > [Yellow]options[/] > [Yellow]colour scheme[/]\n");

      if (s_colourReturnResult != "")
      {
        AnsiConsole.MarkupLine($"[Gray]{s_colourReturnResult}[/]\n");
        s_colourReturnResult = "";
      }
      s_nextMenu = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
          .Title("[green]Select severity level to modify[/]:")
          .WrapAround(true)
          .AddChoices(
            "Return to previous menu",
            "Emergency",
            "Alert",
            "Critical",
            "Error",
            "Warning",
            "Info",
            "Debug"
          ));

      Console.Clear();

      if (s_nextMenu == "Return to previous menu") s_nextMenu = "Options";
      else
      {
        AnsiConsole.MarkupLine($"./ [DarkOrange]Syslog remote store[/] > [Yellow]main[/] > [Yellow]options[/] > [Yellow]colour scheme[/] > [Yellow]changing {s_nextMenu}[/]\n");

        string choice = AnsiConsole.Prompt(
          new SelectionPrompt<string>()
            .Title($"[green]Select colour to change {s_nextMenu} messages to[/]:")
            .WrapAround(true)
            .AddChoices(
              "Return to previous menu",
              "Black",
              "Dark Blue",
              "Dark Green",
              "Dark Cyan",
              "Dark Red",
              "Dark Magenta",
              "Dark Yellow",
              "Gray",
              "Dark Gray",
              "Blue",
              "Green",
              "Cyan",
              "Red",
              "Magenta",
              "Yellow",
              "White"
            ));

        if (choice == "Return to previous menu")
        {
          s_colourReturnResult = "No colour was changed";
          s_nextMenu = "Syslog message severity colour scheme";
        }
        else
        {
          Enum.TryParse(choice.Replace(" ", ""), out ConsoleColor result);
          Color replacementColor = result;
          switch (s_nextMenu)
          {
            case "Emergency":
              s_emergency_0 = replacementColor;
              break;
            case "Alert":
              s_alert_1 = replacementColor;
              break;
            case "Critical":
              s_critical_2 = replacementColor;
              break;
            case "Error":
              s_error_3 = replacementColor;
              break;
            case "Warning":
              s_warning_4 = replacementColor;
              break;
            case "Notification":
              s_notification_5 = replacementColor;
              break;
            case "Info":
              s_info_6 = replacementColor;
              break;
            case "Debug":
              s_debug_7 = replacementColor;
              break;
          }
          s_colourReturnResult = $"{s_nextMenu} was changed to {choice}";
        }

        Console.Clear();

        s_nextMenu = "Syslog message severity colour scheme";
      }
    }

    /// <summary>
    /// Handles the listening port settings menu.
    /// </summary>
    internal static void RunChangeListeningPort()
    {
      bool configured = false;
      int port = ConnectionManager.s_listeningPort;

      while (!configured)
      {
        Console.Clear();
        AnsiConsole.MarkupLine($"./ [DarkOrange]Syslog remote store[/] > [Yellow]main[/] > [Yellow]options[/] > [Yellow]port[/]\n");
        string input = AnsiConsole.Ask<string>("[White]Type new port[/]");
        if (!int.TryParse(input, out port)) continue;
        else if (port > 65535 || port < 0) continue;
        else configured = true;
      }

      ConnectionManager.s_listeningPort = port;
      s_nextMenu = "Options";
      Console.Clear();
    }

    /// <summary>
    /// Handles the log saving settings menu.
    /// </summary>
    internal static void RunLogSavingOptions()
    {
      AnsiConsole.MarkupLine($"./ [DarkOrange]Syslog remote store[/] > [Yellow]main[/] > [Yellow]options[/] > [Yellow]log saving[/]\n");
      s_prevMenu = "Options";
      string choice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
          .Title($"[White]Export logs to a .zip file when exiting the live view?[/]\nCurrently: {ConnectionManager.s_exportLogsOnExit}")
          .WrapAround(true)
          .AddChoices(
            "Yes",
            "No"
          ));
      if (choice == "Yes") { ConnectionManager.s_exportLogsOnExit = true; }
      else ConnectionManager.s_exportLogsOnExit = false;

      s_nextMenu = "Options";
      Console.Clear();
    }

    /// <summary>
    /// Handles the severity selection settings menu while in the live view.
    /// </summary>
    /// <param name="target">Radio name of of active radio.</param>
    /// <param name="inFilteredView">If the current view has filters active.</param>
    /// <returns>True if returning to the unfiltered main view.</returns>
    internal static bool SeveritySelection(string target, bool inFilteredView)
    {
      bool returnValue = false;
      Console.Clear();
      AnsiConsole.MarkupLine($"./ [DarkOrange]Syslog remote store[/] > [Yellow]live view[/] > [Yellow]severity filter[/]\n");

      List<string> options = new List<string> { "Choose severity levels", "Clear severity filter", "Back to live view" };
      if (inFilteredView) options.Add("Return to main unfiltered view");

      string option = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
          .Title($"[White]Filter {target} by severity[/]")
          .WrapAround(true)
          .AddChoices(options));

      switch (option)
      {
        case "Choose severity levels":
          Console.Clear();
          AnsiConsole.MarkupLine($"./ [DarkOrange]Syslog remote store[/] > [Yellow]live view[/] > [Yellow]severity filter[/] > [Yellow]choose levels[/]\n");

          MultiSelectionPrompt<string> prompt = new MultiSelectionPrompt<string>()
            .Title($"[White]Select severity levels to show for {target}[/]")
            .NotRequired()
            .InstructionsText("[grey](Press [blue]<space>[/] to toggle a level, [green]<enter>[/] to accept, select none to show every severity)[/]")
            .WrapAround()
            .AddChoices(App.s_severityNames);
          foreach (int severity in App.s_filteredSeverities) prompt.Select(App.s_severityNames[severity]);

          List<string> chosen = AnsiConsole.Prompt(prompt);
          App.s_filteredSeverities.Clear();
          foreach (string name in chosen) App.s_filteredSeverities.Add(Array.IndexOf(App.s_severityNames, name));
          break;
        case "Clear severity filter":
          App.s_filteredSeverities.Clear();
          break;
        case "Return to main unfiltered view":
          Console.Clear();
          returnValue = true;
          break;
      }

      Console.Clear();
      return returnValue;
    }

    /// <summary>
    /// Handles the radio selection settings menu while in the live view.
    /// </summary>
    /// <param name="inFilteredView">If the current view has filters active.</param>
    /// <returns>True if returning to the unfiltered main view.</returns>
    internal static bool RadioSelection(bool inFilteredView)
    {
      bool returnValue = false;
      Console.Clear();
      AnsiConsole.MarkupLine($"./ [DarkOrange]Syslog remote store[/] > [Yellow]live view[/] > [Yellow]filter by radio[/]\n");

      const string BACK = "Back to live view";
      const string UNFILTERED = "Return to main unfiltered view";

      string[] sources = ConnectionManager.GetSources();
      if (sources.Length == 0) AnsiConsole.MarkupLine("[Gray]No radios have sent any messages yet[/]\n");

      List<string> choices = new List<string> { BACK };
      if (inFilteredView) choices.Add(UNFILTERED);
      choices.AddRange(sources);

      string choice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
          .Title("[White]Select the radio (radio name) to show messages from[/]")
          .WrapAround(true)
          .AddChoices(choices));

      Console.Clear();
      if (choice == UNFILTERED) returnValue = true;
      if (choice != BACK) App.s_filteredRadio = choice;
      return returnValue;
    }

    /// <summary>
    /// Handles the log exporting menu.
    /// </summary>
    internal static void RunExportLogs()
    {
      Console.Clear();
      AnsiConsole.MarkupLine($"./ [DarkOrange]Syslog remote store[/] > [Yellow]live view[/] > [Yellow]export logs[/]\n");

      if (!ConnectionManager.HasLogsToExport())
      {
        ConnectionManager.ExportLogs(null);
        AnsiConsole.MarkupLine("[Gray]No messages were received, nothing was exported[/]\n");
      }
      else
      {
        string fileName = AnsiConsole.Prompt(
          new TextPrompt<string>("[White]Type a name for the exported .zip file[/]")
            .DefaultValue("logs")
            .Validate(name =>
            {
              ValidationResult? validationResult;
              string zipName = name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) ? name : name + ".zip";
              if (name.Trim() == "" || name.IndexOfAny(Path.GetInvalidFileNameChars()) != -1) validationResult = ValidationResult.Error("[Red]That is not a valid file name[/]");
              if (File.Exists(Path.Combine(Directory.GetCurrentDirectory(), zipName))) validationResult = ValidationResult.Error("[Red]A file with that name already exists[/]");
              else validationResult = ValidationResult.Success();
              return validationResult;
            }));

        if (!fileName.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) fileName += ".zip";
        string zipPath = ConnectionManager.ExportLogs(fileName)!;
        AnsiConsole.MarkupLine($"\n[Green]Logs exported to[/] {Markup.Escape(zipPath)}\n");
      }

      AnsiConsole.MarkupLine("[Gray]Press any key to return to the main menu[/]");
      Console.ReadKey(true);
      Console.Clear();
    }
  }
}
