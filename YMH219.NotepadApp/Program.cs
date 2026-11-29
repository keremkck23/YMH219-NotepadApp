namespace YMH219.NotepadApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new Form
        {
            Text = "YMH219 Not Defteri",
            Width = 960,
            Height = 620,
            StartPosition = FormStartPosition.CenterScreen
        });
    }
}
