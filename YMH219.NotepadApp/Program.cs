using YMH219.NotepadApp.Forms;

namespace YMH219.NotepadApp;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        string varsayilanVeriYolu = Path.Combine(AppContext.BaseDirectory, "Data", "notlar.json");
        string? screenshotDir = null;

        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--screenshot-dir" && i + 1 < args.Length)
            {
                screenshotDir = args[++i];
            }
            else if (args[i] == "--data-file" && i + 1 < args.Length)
            {
                varsayilanVeriYolu = args[++i];
            }
        }

        using var form = new MainForm(varsayilanVeriYolu, screenshotDir);
        Application.Run(form);
    }
}
