using System.Drawing;

namespace Syslog_Remote_Store
{
  internal static class ProgramState
  {
    private static bool s_running = true;
    private static bool s_inMenu = true;

    static void Main()
    {
      while (s_running) Run();
    }

    internal static void Run()
    {
      if (UI.s_windowWidth != Console.WindowWidth) UI.UpdateWindowConstraint();
      while (s_inMenu) RunMenu();
    }

    private static void RunMenu()
    {
      UI.MainMenu();
      int currentMenu = UI.GetMenuInput(1, 3, 9);

      switch (currentMenu)
      {
        case 1:
          s_inMenu = false;
          break;
        case 2:
          RunSettings();
          break;
        case 3:
          LoadSettings();
          break;
      }
    }
    private static void RunSettings()
    {
      UI.Settings();
      int currentMenu = UI.GetMenuInput(0, 2, 9);

      switch (currentMenu)
      {
        case 0:
          return;
        case 1:
          RunColourSchemeSettings();
          break;
        case 2:
          RunIPSettings();
          break;
        case 3:
          RunPortSettings();
          break;
      }
    }
    private static void RunColourSchemeSettings()
    {
      UI.ColourScheme();
      int colourSelection = UI.GetMenuInput(0, 5, 12);

      switch (colourSelection)
      {
        case 0:
          return;
        default:
          RunColourSchemeChangeSettings(colourSelection);
          UI.DrawNotification(Console.WindowHeight - 2, 2, "info", "New colour set.");
          break;
      }
    }
    private static void RunColourSchemeChangeSettings(int selection)
    {
      UI.ColourSchemeSelection(selection);

      while (true)
      {
        try
        {
          string input = UI.ReadLineThenClear(9, 2);

          if (input == "" || input == null) UI.DrawNotification(Console.WindowHeight - 2, 2, "error", "Input cannot be empty.");
          else if (!Enum.TryParse(input, true, out ConsoleColor selectedColour)) UI.DrawNotification(Console.WindowHeight - 2, 2, "error", "Invalid colour entered.");
          else
          {
            UI.SetColour(selection, selectedColour);
            break;
          }
        }
        catch
        {
          UI.DrawNotification(Console.WindowHeight - 2, 2, "error", "An error occured during colour input sequence.");
          continue;
        }
      }

    }
    private static void RunIPSettings()
    {
      UI.IPSettings();
      // Add implementation later
    }
    private static void RunPortSettings()
    {
      UI.PortSettings();
      // Add implementation later

    }
    private static void RunLoadSettings()
    {
      UI.LoadSettings();
      // Add implementation later
    }

  }
}