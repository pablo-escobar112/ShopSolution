using System;
using System.IO;
using System.Windows;

namespace Presentation
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Ensure data file exists
            string filePath = "ProductsData.txt";
            if (!File.Exists(filePath))
            {
                try
                {
                    // DataTier will create it automatically, but just in case
                    File.WriteAllLines(filePath, new[]
                    {
                        "Rice 1 kg / 120.11 / 54 / Magnit",
                        "Ballpoint pen / 23.00 / 15 / Pencil Mall",
                        "Notebook 12 sheets / 15.00 / 200 / GeoBook",
                        "Notebook 60 sheets / 90.70 / 300 / GeoBook",
                        "Cake 1 kg / 450 / 4 / Magnit",
                        "Milk 1 liter / 80.50 / 25 / Magnit",
                        "Programming book / 1500.00 / 3 / GeoBook",
                        "Instant coffee / 350.00 / 10 / Pencil Mall"
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to create data file: {ex.Message}",
                                  "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
    }
}