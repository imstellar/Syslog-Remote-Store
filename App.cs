global using Spectre.Console;

namespace Syslog_Remote_Store
{
  // Spectre.Console .NET library is required to run this project
  // If you encounter errors building the app run:
  // dotnet add package Spectre.Console
  // from your terminal the "Developer PowerShell, found in View > Terminal

  internal static class App
  {
    internal static string s_filepath = "./config.txt";

    static void Main()
    {
      while (!Menu.s_appRunning && !Menu.s_isQuitting)
      {
        if (Menu.s_inMainMenu) Menu.RunMainMenu();
        else Menu.NavigateMenus();
      }
      
      while (Menu.s_appRunning && !Menu.s_isQuitting)
      {
        TickApp();
        if (InputAvailable()) ProcessInput();
      }

      if(Menu.s_isQuitting) AnsiConsole.MarkupLine($"Goodbye\n");
    }

    private static void TickApp()
    {
      // Data to constantly update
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
  }
}
