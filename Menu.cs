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

    internal static Color s_debugColour = Color.Green;
    internal static Color s_infoColour = Color.White;
    internal static Color s_warningColour = Color.Yellow;
    internal static Color s_errorColour = Color.Red;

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
            "Load options",
            "Quit"
          ));

      Console.Clear();
      s_inMainMenu = false;
      s_prevMenu = "Main Menu";
    }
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
          case "Load options":
            //    RunLoadOptionsFromFile();
            break;
          case "Syslog message severity colour scheme":
            RunChangeColourScheme();
            break;
          case "Change listening address(-es)":
            //    RunChangeListeningAddress();
            break;
          case "Change listening port":
            //    RunChangeListeningPort();
            break;

          // Loading from file menu(s)
          case "Select different file":
            //    RunLoadFromDifferentFile();
            break;
          case "Load from selected file":
            //    App.LoadConfig();
            break;
        }
      }
    }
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
            "Change listening address(-es)",
            "Change listening port"
          ));

      Console.Clear();
    }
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
            "Debug",
            "Info",
            "Warning",
            "Error"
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
            case "Debug":
              s_debugColour = replacementColor;
              break;
            case "Info":
              s_infoColour = replacementColor;
              break;
            case "Warning":
              s_warningColour = replacementColor;
              break;
            case "Error":
              s_errorColour = replacementColor;
              break;
          }
          s_colourReturnResult = $"{s_nextMenu} was changed to {choice}";
        }

        Console.Clear();

        s_nextMenu = "Syslog message severity colour scheme";

      }
    }

    /*
    internal static void RunLoadOptionsFromFile()
    {
      AnsiConsole.MarkupLine($"./ [DarkOrange]Syslog remote store[/] > [Yellow]main[/] > [Yellow]load[/]\n");

      s_nextMenu = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
          .Title($"[White]Loading from file[/] [Green]{ConnectionManager.s_filepath}[/]")
          .WrapAround(true)
          .AddChoices(
            "Return to previous menu",
            "Select different file",
            "Load from selected file"
          ));

      Console.Clear();
    }
    */
  }
}
