using BusinessLogic;
using DataTier;
using System.Linq;
using System.Windows;

namespace Presentation
{
    public partial class MainWindow : Window
    {
        private ShopManager _shopManager;

        public MainWindow()
        {
            InitializeComponent();

            // Create business logic object and set as DataContext
            _shopManager = new ShopManager();
            this.DataContext = _shopManager;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var newProduct = new DataTier.Product
            {
                Name = "New Product",
                Price = 0,
                Quantity = 1,
                Store = "Store"
            };

            _shopManager.AddProduct(newProduct);

            // Select the last product
            if (_shopManager.ProductList.Count > 0)
            {
                ProductsListBox.SelectedItem = _shopManager.ProductList.Last();
                ProductsListBox.ScrollIntoView(ProductsListBox.SelectedItem);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsListBox.SelectedItem is ProductViewModel selected)
            {
                _shopManager.RemoveProduct(selected);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            _shopManager.SaveData();
            MessageBox.Show("Data saved successfully!", "Save",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            _shopManager.LoadData();
            MessageBox.Show("Data refreshed!", "Refresh",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}