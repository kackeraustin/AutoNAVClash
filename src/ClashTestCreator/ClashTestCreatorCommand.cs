using System;
using Autodesk.Navisworks.Api;
using Autodesk.Navisworks.Api.Plugins;

namespace ClashTestCreator
{
    [PluginAttribute("ClashTestCreator.Command",
        "Clash Test Creator Command",
        DisplayName = "Clash Test Creator",
        ToolTip = "Launch Clash Test Creator")]
    public class ClashTestCreatorCommand : AddInPlugin
    {
        public override int Execute(params string[] parameters)
        {
            try
            {
                // Check if document is open
                if (Application.ActiveDocument == null)
                {
                    System.Windows.MessageBox.Show(
                        "Please open a Navisworks document before using Clash Test Creator.",
                        "No Document Open",
                        System.Windows.MessageBoxButton.OK,
                        System.Windows.MessageBoxImage.Warning);
                    return 1;
                }

                // Launch main dialog
                var dialog = new UI.MainDialog();
                dialog.ShowDialog();

                return 0;
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    $"Error: {ex.Message}\n\n{ex.StackTrace}",
                    "Clash Test Creator Error",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
                return 1;
            }
        }
    }
}
