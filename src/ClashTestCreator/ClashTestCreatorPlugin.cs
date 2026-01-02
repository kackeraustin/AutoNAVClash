using System;
using Autodesk.Navisworks.Api.Plugins;

namespace ClashTestCreator
{
    [Plugin("ClashTestCreator.Plugin", "Clash Test Creator",
        DisplayName = "Clash Test Creator",
        ToolTip = "Automates clash test creation based on search set folder structure")]
    [RibbonLayout("ClashTestCreator.ribbon.xaml")]
    [RibbonTab("ID_ClashTestCreator_Tab", DisplayName = "Clash Tools")]
    [Command("ID_ClashTestCreator_Command",
        DisplayName = "Clash Test\nCreator",
        Icon = "clash_icon_16.png",
        LargeIcon = "clash_icon_32.png",
        ToolTip = "Create clash tests automatically from search set structure")]
    public class ClashTestCreatorPlugin : CommandHandlerPlugin
    {
        public override int ExecuteCommand(string commandId, params string[] parameters)
        {
            switch (commandId)
            {
                case "ID_ClashTestCreator_Command":
                    return ExecuteClashTestCreator();
                default:
                    return 0;
            }
        }

        private int ExecuteClashTestCreator()
        {
            try
            {
                var dialog = new UI.MainDialog();
                dialog.ShowDialog();
                return 0;
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    $"Error launching Clash Test Creator: {ex.Message}",
                    "Error",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
                return 1;
            }
        }
    }
}
