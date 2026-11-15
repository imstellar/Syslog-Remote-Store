using System.Net.Sockets;

namespace Syslog_Remote_Store
{
  internal struct LiveView
  {
    internal int menuIndex = 0;
    internal Markup hint;
    internal Table topTable;
    internal Table bottomTable;
    internal Rows rootLayout;

    public LiveView() {
      hint = new Markup("(S) Filter by severity | (R) Filter by radio | (Q) Main Menu | (C) Clear Logs");
      topTable = new Table()
        .Expand()
        .AddColumn("Protocol", col => col.Width(10))
        .AddColumn("IP Address")
        .AddColumn("IP Version")
        .AddColumn("Port")
        .AddColumn("Messages");
      bottomTable = new Table()
        .Expand()
        .AddColumn("Received messages");
      rootLayout = new Rows(hint, topTable, bottomTable);
      menuIndex = 0;
    }
    internal void ChangeView(int newIndex, LiveDisplayContext ctx)
    {
      switch(newIndex)
      {
        case 0:


          rootLayout = new Rows(hint, topTable, bottomTable);
          break;
        case 1:
          break;
        default:
          hint = new Markup("(S) Filter by severity | (R) Filter by radio | (Q) Main Menu | (C) Clear All Logs");
          topTable = new Table()
            .Expand()
            .AddColumn("Protocol", col => col.Width(10))
            .AddColumn("IP Address")
            .AddColumn("IP Version")
            .AddColumn("Port")
            .AddColumn("Messages");
          bottomTable = new Table()
            .Expand()
            .AddColumn("Received messages");
          rootLayout = new Rows(hint, topTable, bottomTable);
          break;
      }
      ctx.UpdateTarget(rootLayout);
    }
    internal void UpdateView()
    {
      topTable.Rows.Clear();
      switch (menuIndex)
      {
        // Unfiltered live view update logic
        case 0:
          foreach (Connection connection in ConnectionManager.s_connections)
          {
            topTable.AddRow(
              connection.connectionType,
              connection.ipAddress.ToString(),
              connection.ipAddress.AddressFamily == AddressFamily.InterNetworkV6 ? "[blue]IPv6[/]" : "[green]IPv4[/]",
              connection.port.ToString(),
              connection.messages.Count.ToString()
            );
            if (ConnectionManager.s_logs.TryDequeue(out string? log)) App.ProcessNewLog(log, this);
          }
          break;
      }
    }
  }
}
