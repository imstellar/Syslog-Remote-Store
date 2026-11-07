namespace Syslog_Remote_Store
{
  internal static class Menu
  {
    internal static bool s_inMainMenu = true;
    internal static string? s_nextMenu;
    internal static bool s_appRunning = false;
    internal static bool s_isQuitting = false;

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
    }
    internal static void NavigateMenus()
    {
      while (s_nextMenu != "")
      {
        switch (s_nextMenu)
        {
          case "Quit":
            s_isQuitting = true;
            s_nextMenu = "";
            break;
          case "Start app":
            s_appRunning = true;
            s_inMainMenu = false;
            s_nextMenu = "";
            break;
          case "Return to main menu":
            s_inMainMenu = true;
            s_nextMenu = "";
            break;
          case "Options":
            s_inMainMenu = false;
            RunOptions();
            break;
          case "Load options":
            s_inMainMenu = false;
            RunLoadOptionsFromFile();
            break;
          case "Syslog message severity colour scheme":
            RunChangeColourScheme();
            break;
          case "Change listening address(-es)":
            RunChangeListeningAddress();
            break;
          case "Change listening port":
            RunChangeListeningPort();
            break;
          case "Select different file":
            RunLoadFromDifferentFile();
            break;
          case "Load from selected file":
            App.LoadConfig();
            break;
        }
      }
    }
    internal static void RunOptions()
    {
      AnsiConsole.MarkupLine($"./ [DarkOrange]Syslog remote store[/] > [Yellow]main[/] > [Yellow]options[/]\n");

      s_nextMenu = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
          .Title("[green]Select an option[/]:")
          .WrapAround(true)
          .AddChoices(
            "Return to main menu",
            "Syslog message severity colour scheme", 
            "Change listening address(-es)",
            "Change listening port"
          ));

      Console.Clear();
    }
    internal static void RunLoadOptionsFromFile()
    {
      AnsiConsole.MarkupLine($"./ [DarkOrange]Syslog remote store[/] > [Yellow]main[/] > [Yellow]load[/]\n");

      s_nextMenu = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
          .Title($"[White]Loading from file[/] [Green]{App.s_filepath}[/]")
          .WrapAround(true)
          .AddChoices(
            "Return to main menu",
            "Select different file",
            "Load from selected file"
          ));

      Console.Clear();
    }
  }
}
