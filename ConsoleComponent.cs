using System;
namespace Syslog_Remote_Store
{
  internal class ConsoleComponent
  {
    // Constants
    private const int _COLUMN_PADDING = 2;

    // Variables
    private ConsoleColor _foreground;
    private ConsoleColor _background;
    private int _col;
    private int _row;
    private string _text;

    // Constructor
    public ConsoleComponent()
    {
      _foreground = ConsoleColor.White;
      _background = ConsoleColor.Black;
      _col = _COLUMN_PADDING;
      _row = 1;
      _text = string.Empty;
    }

    // Methods
    public ConsoleComponent TextColour(ConsoleColor colour)
    {
      _foreground = colour;
      return this;
    }
    public ConsoleComponent BackgroundColour(ConsoleColor colour)
    {
      _background = colour;
      return this;
    }
    public ConsoleComponent Row(int row)
    {
      _row = row;
      return this;
    }
    public ConsoleComponent Column(int col)
    {
      _col = col;
      return this;
    }
    public ConsoleComponent Text(string text)
    {
      _text = text;
      return this;
    }
    public ConsoleComponent Active()
    {
      _foreground = ConsoleColor.Green;
      _text = $"> {_text}";
      return this;
    }
    public ConsoleComponent Inactive()
    {
      _foreground = ConsoleColor.White;
      _text = _text.Substring(2);
      return this;
    }
    public void Write()
    {
      ConsoleColor prevForeground = Console.ForegroundColor;
      ConsoleColor prevBackground = Console.BackgroundColor;

      UI.ClearLine(_row);
      Console.SetCursorPosition(_col, _row);
      if (prevForeground == _foreground && prevBackground == _background) 
        Console.Write(_text);
      else
      {
        Console.ForegroundColor = _foreground;
        Console.BackgroundColor = _background;
        Console.Write(_text);
        Console.ForegroundColor = prevForeground;
        Console.BackgroundColor = prevBackground;
      }
    }
  }
}