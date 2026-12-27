using LabEquipmentSystem.UI;

namespace LabEquipmentSystem;

internal static class Program
{
    [STAThread] // مطلوب لتطبيقات Windows Forms
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
