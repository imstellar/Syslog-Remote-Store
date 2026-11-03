namespace Syslog_Remote_Store
{
  internal static class ProgramState
  {
    private static bool s_running = true;
    private static bool s_inMenu = true;

    private static int s_menuSelection = 1;

    static void Main()
    {
      Console.CursorVisible = false;

      ConsoleComponent[] components = UI.ComposeMainMenu();
      UI.DisplayComponents(components);

      while (s_running)
      {
        if (UI.s_windowWidth != Console.WindowWidth) UI.UpdateWindowConstraint();
        if (s_inMenu) s_menuSelection = Navigate(components, s_menuSelection);
      }

      Console.Clear();
      new ConsoleComponent()
        .Text("Goodbye \n")
        .Row(1)
        .TextColour(ConsoleColor.Blue)
        .Write();
    }
    internal static int Navigate(ConsoleComponent[] components, int selectionIndex)
    {
      string input;
      bool stop = false;

      while (!stop)
      {
        while (!Console.KeyAvailable) continue;
        input = Console.ReadKey(true).Key.ToString();
        if (input != "UpArrow" && input != "DownArrow" && input != "Enter" && input != "Q")
        {
          new ConsoleComponent()
            .Text($"Input must be an up/down arrow or enter. got {input}")
            .TextColour(ConsoleColor.Red)
            .Row(Console.WindowHeight - 2)
            .Write();
          continue;
        }
        else
        {
          switch (input)
          {
            case "UpArrow":
              if (selectionIndex == 1)
              {
                components[selectionIndex - 1].Inactive().Write();
                components[components.Length - 1].Active().Write();
                selectionIndex = components.Length;
              }
              else
              {
                components[selectionIndex - 1].Inactive().Write();
                components[selectionIndex - 2].Active().Write();
                selectionIndex -= 1;
              }
              break;
            case "DownArrow":
              if (selectionIndex == components.Length) {
                components[selectionIndex - 1].Inactive().Write();
                components[0].Active().Write();
                selectionIndex = 1;
              }
              else
              {
                components[selectionIndex - 1].Inactive().Write();
                components[selectionIndex].Active().Write();
                selectionIndex += 1;
              }
              break;
            case "Enter":
              stop = true;
              break;
            case "Q":
              s_running = false;
              s_inMenu = false;
              stop = true;
              break;
          }
        }
      }
      return selectionIndex;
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