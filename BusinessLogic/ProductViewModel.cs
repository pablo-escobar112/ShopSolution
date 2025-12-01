using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BusinessLogic
{
    public class ProductViewModel : INotifyPropertyChanged
    {
        private DataTier.Product _product;

        public ProductViewModel(DataTier.Product product)
        {
            _product = product ?? throw new ArgumentNullException(nameof(product));
        }

        // Properties for data binding
        public string ProductName
        {
            get => _product.Name;
            set
            {
                if (_product.Name != value)
                {
                    _product.Name = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(ProductDisplay));
                }
            }
        }

        public decimal ProductPrice
        {
            get => _product.Price;
            set
            {
                if (_product.Price != value)
                {
                    _product.Price = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TotalItemCost));
                    OnPropertyChanged(nameof(ProductDisplay));
                }
            }
        }

        public int ProductQuantity
        {
            get => _product.Quantity;
            set
            {
                if (_product.Quantity != value)
                {
                    _product.Quantity = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TotalItemCost));
                    OnPropertyChanged(nameof(ProductDisplay));
                }
            }
        }

        public string ProductStore
        {
            get => _product.Store;
            set
            {
                if (_product.Store != value)
                {
                    _product.Store = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(ProductDisplay));
                }
            }
        }

        // Calculated properties (read-only)
        public decimal TotalItemCost => _product.Price * _product.Quantity;

        public string ProductDisplay =>
            $"{_product.Name} - {_product.Store} ({_product.Price:C} × {_product.Quantity})";

        // Internal access to original product
        internal DataTier.Product OriginalProduct => _product;

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}