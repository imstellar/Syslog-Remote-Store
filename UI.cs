namespace Syslog_Remote_Store
{
  public static class UI
  {
    // Constant variables
    private const int _LEFT_PADDING = 2;
    private const ConsoleColor _HEADING_TEXT = ConsoleColor.Black;
    private const ConsoleColor _HEADING_BACKGROUND = ConsoleColor.White;

    // Private variables
    private static ConsoleColor s_debugColour = ConsoleColor.DarkBlue;
    private static ConsoleColor s_infoColour = ConsoleColor.Black;
    private static ConsoleColor s_infoBackgroundColour = ConsoleColor.White;
    private static ConsoleColor s_warningColour = ConsoleColor.Yellow;
    private static ConsoleColor s_errorColour = ConsoleColor.Red;
    private static string? s_clearString;

    // Internal variables
    internal static int? s_windowWidth;

    // Functionality
    internal static void UpdateWindowConstraint()
    {
      s_windowWidth = Console.WindowWidth - _LEFT_PADDING;
      for (int i = 0; i < s_windowWidth; i++) s_clearString += " ";
    }

    internal static void DisplayComponents(ConsoleComponent[] components)
    {
      foreach (ConsoleComponent component in components) component.Write();
    }

    private static void DisplayMenuInstructions(int activeMenuItems)
    {
      new ConsoleComponent()
        .TextColour(ConsoleColor.Cyan)
        .Row(activeMenuItems + 4)
        .Text("Arrow keys to navigate, Enter to confirm or Q to quit")
        .Write();
    }
    internal static ConsoleComponent[] ComposeMainMenu()
    {
      new ConsoleComponent()
        .Text(" Syslog remote store / Main menu ")
        .TextColour(_HEADING_TEXT)
        .BackgroundColour(_HEADING_BACKGROUND)
        .Write();

      ConsoleComponent[] components = {
        new ConsoleComponent()
          .Text("Start with current settings")
          .Row(3)
          .Active(),
        new ConsoleComponent()
          .Text("Modify settings")
          .Row(4),
        new ConsoleComponent()
          .Text("Load settings from file")
          .Row(5)
      };
      DisplayMenuInstructions(components.Length);

      return components;
    }
    internal static void Settings()
    {
      Console.Clear();
      DrawOver(1, _LEFT_PADDING, " Syslog Remote Store / Main Menu / Settings ", ConsoleColor.DarkBlue, ConsoleColor.White);

      DrawOver(3, _LEFT_PADDING, "0 - Return to main menu", ConsoleColor.White);
      DrawOver(4, _LEFT_PADDING, "1 - Syslog message severity colour scheme", ConsoleColor.White);
      DrawOver(5, _LEFT_PADDING, "2 - Change listening address(-es)", ConsoleColor.White);
      DrawOver(5, _LEFT_PADDING, "3 - Change listening port", ConsoleColor.White);

      DrawOver(7, _LEFT_PADDING, "(0-2)", ConsoleColor.Cyan);

      DrawOver(Console.WindowHeight - 1, _LEFT_PADDING, "CTRL + C to quit", ConsoleColor.Blue);
    }
    internal static void ColourScheme()
    {
      Console.Clear();
      DrawOver(1, _LEFT_PADDING, " Syslog Remote Store / Main Menu / Settings / Colours ", ConsoleColor.DarkBlue, ConsoleColor.White);

      DrawOver(3, _LEFT_PADDING, "0 - Return to main menu", ConsoleColor.White);
      DrawOver(4, _LEFT_PADDING, "1 - Debug colour", ConsoleColor.White);
      DrawOver(5, _LEFT_PADDING, "2 - Info colour", ConsoleColor.White);
      DrawOver(6, _LEFT_PADDING, "3 - Info background colour", ConsoleColor.White);
      DrawOver(7, _LEFT_PADDING, "4 - Warning colour", ConsoleColor.White);
      DrawOver(8, _LEFT_PADDING, "5 - Error colour", ConsoleColor.White);

      DrawOver(10, _LEFT_PADDING, "(0-5)", ConsoleColor.Cyan);

      DrawOver(Console.WindowHeight - 1, _LEFT_PADDING, "CTRL + C to quit", ConsoleColor.Blue);
    }
    internal static void ColourSchemeSelection(int selection)
    {
      string colourName = "";
      string currentColour = "";
      switch (selection)
      {
        case 1:
          colourName = "Debug";
          currentColour = s_debugColour.ToString();
          break;
        case 2:
          colourName = "Info";
          currentColour = s_infoColour.ToString();
          break;
        case 3:
          colourName = "Info background";
          currentColour = s_infoBackgroundColour.ToString();
          break;
        case 4:
          colourName = "Warning";
          currentColour = s_warningColour.ToString();
          break;
        case 5:
          colourName = "Error";
          currentColour = s_errorColour.ToString();
          break;
      }

      Console.Clear();
      DrawOver(1, _LEFT_PADDING, $" Syslog Remote Store / Main Menu / Settings / Colours / {colourName} colour", ConsoleColor.DarkBlue, ConsoleColor.White);

      DrawOver(3, _LEFT_PADDING, "Black, DarkBlue, DarkGreen, DarkCyan, DarkRed", ConsoleColor.White);
      DrawOver(4, _LEFT_PADDING, "DarkMagenta, DarkYellow, Gray, DarkGray, Blue", ConsoleColor.White);
      DrawOver(5, _LEFT_PADDING, "Green, Cyan, Red, Magenta, Yellow or White", ConsoleColor.White);

      DrawOver(7, _LEFT_PADDING, $"Type new colour name for {colourName}, currently {currentColour}", ConsoleColor.Cyan);

      DrawOver(Console.WindowHeight - 1, _LEFT_PADDING, "CTRL + C to quit", ConsoleColor.Blue);
    }
    internal static void SetColour(int index, ConsoleColor selection)
    {
      switch (index)
      {
        case 1:
          s_debugColour = selection;
          break;
        case 2:
          s_infoColour = selection;
          break;
        case 3:
          s_infoBackgroundColour = selection;
          break;
        case 4:
          s_warningColour = selection;
          break;
        case 5:
          s_errorColour = selection;
          break;
      }
    }
    internal static void IPSettings()
    {
      Console.Clear();
      DrawOver(1, _LEFT_PADDING, " Syslog Remote Store / Main Menu / Settings / Listening address(-es) ", ConsoleColor.DarkBlue, ConsoleColor.White);

      DrawOver(3, _LEFT_PADDING, "0 - Return to main menu", ConsoleColor.White);
      // automatically get all present ip interfaces and list them here
      // include IP address type IPv4 or IPv6

      DrawOver(Console.WindowHeight - 1, _LEFT_PADDING, "CTRL + C to quit", ConsoleColor.Blue);
    }
    internal static void PortSettings()
    {
      // Add implementation later

    }
    internal static void LoadSettings()
    {
      // Add implementation later

    }
    internal static int GetMenuInput(int min, int max, int row)
    {
      int output;
      while (true)
      {
        try
        {
          string input = ReadLineThenClear(row, 2);

          if (input == "" || input == null) DrawNotification(Console.WindowHeight - 2, 2, "error", "Input cannot be empty.");
          else if (!int.TryParse(input, out output)) DrawNotification(Console.WindowHeight - 2, 2, "error", "Input must be a number.");
          else if (output < min || output > max) DrawNotification(Console.WindowHeight - 2, 2, "error", "Input is out of range.");
          else break;
        }
        catch
        {
          DrawNotification(Console.WindowHeight - 2, 2, "error", "An error occured during menu input sequence.");
          continue;
        }
      }
      return output;
    }

    /// <summary>
    /// Clears any lines specified in the parameters.
    /// </summary>
    /// <param name="lines">The rows to clear</param>
    public static void ClearLine(params int[] lines)
    {
      foreach (int line in lines)
      {
        Console.SetCursorPosition(0, line);
        Console.Write(s_clearString);
      }
    }

    /// <summary>
    /// Writes coloured text to the console from a specified row and column.
    /// </summary>
    /// <param name="row">The row to draw over.</param>
    /// <param name="col">The column to draw over, 4 is recommended for a more sleek design.</param>
    /// <param name="value">The string or text to write to the specified row.</param>
    /// <param name="args">First color represents text, second represents background</param>
    public static void DrawOver(int row, int col, string value, params ConsoleColor[] args)
    {
      ClearLine(row);
      Console.SetCursorPosition(col, row);
      if (args.Length > 0)
      {
        Console.ForegroundColor = args[0];
        if (args.Length > 1)
        {
          Console.BackgroundColor = args[1];
        }
      }
      Console.Write(value);
      Console.ResetColor();
    }

    /// <summary>   
    /// Allows the user to input something, clearing the input row after.
    /// </summary>
    /// <param name="row">The row to set the cursor position to before getting user input.</param>
    /// <param name="col">The column to set the cursor position to before getting user input, 4 is recommended for a more sleek design.</param>
    /// <returns>The user input.</returns>
    public static string ReadLineThenClear(int row, int col)
    {
      Console.SetCursorPosition(col, row);
      string? input = Console.ReadLine();
      ClearLine(row);
      return input!;
    }

    /// <summary>
    /// Displays a notification with styling based on the severity of the notification.
    /// </summary>
    /// <param name="row">The row to display the message or notification from.</param>
    /// <param name="col">The column to display the message or notification from, 4 is recommended for a more sleek design.</param>
    /// <param name="severity">Must be, debug, info, warning or error.</param>
    /// <param name="message">The message or notification to write.</param>
    public static void DrawNotification(int row, int col, string severity, string message)
    {
      ClearLine(row);
      Console.SetCursorPosition(col, row);
      switch (severity)
      {
        case "debug":
          Console.ForegroundColor = s_debugColour;
          break;
        case "info":
          Console.BackgroundColor = s_infoBackgroundColour;
          Console.ForegroundColor = s_infoColour;
          break;
        case "warning":
          Console.ForegroundColor = s_warningColour;
          break;
        case "error":
          Console.ForegroundColor = s_errorColour;
          break;
      }
      Console.WriteLine(message);
      Console.ResetColor();
    }
  }
}