using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BusinessLogic
{
    public class ShopManager : INotifyPropertyChanged
    {
        private ObservableCollection<ProductViewModel> _products;
        private readonly string _filePath = "ProductsData.txt";

        public ShopManager()
        {
            _products = new ObservableCollection<ProductViewModel>();
            LoadData();
        }

        public void LoadData()
        {
            _products.Clear();

            var data = DataTier.ProductRepository.GetAllProducts(_filePath);

            foreach (var product in data)
            {
                _products.Add(new ProductViewModel(product));
            }

            // Notify about changes
            NotifyAllProperties();
        }

        public void SaveData()
        {
            var originalProducts = _products.Select(p => p.OriginalProduct).ToList();
            DataTier.ProductRepository.SaveAllProducts(originalProducts, _filePath);
        }

        public void AddProduct(DataTier.Product product)
        {
            _products.Add(new ProductViewModel(product));
            NotifyAllProperties();
        }

        public void RemoveProduct(ProductViewModel product)
        {
            if (_products.Contains(product))
            {
                _products.Remove(product);
                NotifyAllProperties();
            }
        }

        // Properties for data binding (all read-only)

        public ObservableCollection<ProductViewModel> ProductList => _products;

        public string ShopName => "Product Analysis by Store";

        // 1. Total cost of products in each store
        public Dictionary<string, decimal> TotalCostByStore
        {
            get
            {
                if (!_products.Any())
                    return new Dictionary<string, decimal>();

                return _products
                    .GroupBy(p => p.ProductStore)
                    .ToDictionary(g => g.Key, g => g.Sum(p => p.TotalItemCost));
            }
        }

        // 2. Stores with minimal product assortment
        public List<string> StoresWithMinimalAssortment
        {
            get
            {
                if (!_products.Any())
                    return new List<string>();

                var groups = _products
                    .GroupBy(p => p.ProductStore)
                    .Select(g => new { Store = g.Key, Count = g.Count() })
                    .ToList();

                var minCount = groups.Min(g => g.Count);
                return groups
                    .Where(g => g.Count == minCount)
                    .Select(g => $"{g.Store} ({g.Count} products)")
                    .ToList();
            }
        }

        // General statistics (read-only)
        public decimal TotalOverallCost => _products.Sum(p => p.TotalItemCost);

        public int TotalProductCount => _products.Count;

        private void NotifyAllProperties()
        {
            OnPropertyChanged(nameof(ProductList));
            OnPropertyChanged(nameof(TotalCostByStore));
            OnPropertyChanged(nameof(StoresWithMinimalAssortment));
            OnPropertyChanged(nameof(TotalOverallCost));
            OnPropertyChanged(nameof(TotalProductCount));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}