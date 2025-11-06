using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using WpfApp.Models;
using WpfApp.Services;

namespace WpfApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IProductService _service;

        public ObservableCollection<Product> Products { get; } = new();
        public ObservableCollection<Category> Categories { get; } = new();

        private Product? _selectedProduct;
        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                if (value != null)
                {
                    EditingProduct = new Product
                    {
                        ProductId = value.ProductId,
                        Name = value.Name,
                        Price = value.Price,
                        Stock = value.Stock,
                        CategoryId = value.CategoryId,
                        ExpirationDate = value.ExpirationDate
                    };
                }
                OnPropertyChanged(nameof(SelectedProduct));
            }
        }

        private Product _editingProduct = new() { ExpirationDate = DateTime.Today };
        public Product EditingProduct
        {
            get => _editingProduct;
            set { _editingProduct = value; OnPropertyChanged(nameof(EditingProduct)); }
        }

        private string _validationMessage = string.Empty;
        public string ValidationMessage { get => _validationMessage; set { _validationMessage = value; OnPropertyChanged(nameof(ValidationMessage)); } }

        private string _searchText = string.Empty;
        public string SearchText { get => _searchText; set { _searchText = value; OnPropertyChanged(nameof(SearchText)); } }

        public RelayCommand SearchCommand { get; }
        public RelayCommand NewCommand { get; }
        public RelayCommand SaveCommand { get; }
        public RelayCommand DeleteCommand { get; }

        public MainViewModel(IProductService service)
        {
            _service = service;

            SearchCommand = new RelayCommand(_ => Search());
            NewCommand = new RelayCommand(_ => New());
            SaveCommand = new RelayCommand(_ => Save());
            DeleteCommand = new RelayCommand(_ => Delete());

            LoadData();
        }

        private void LoadData()
        {
            Products.Clear();
            foreach (var p in _service.GetProducts()) Products.Add(p);
            Categories.Clear();
            foreach (var c in _service.GetCategories()) Categories.Add(c);
        }

        private void Search()
        {
            Products.Clear();
            foreach (var p in _service.SearchProducts(SearchText)) Products.Add(p);
        }

        private void New()
        {
            EditingProduct = new Product { ExpirationDate = DateTime.Today };
            SelectedProduct = null;
            ValidationMessage = string.Empty;
        }

        private bool Validate(out string message)
        {
            if (string.IsNullOrWhiteSpace(EditingProduct.Name))
            {
                message = "Nombre es obligatorio."; return false;
            }
            if (EditingProduct.Price <= 0)
            {
                message = "Precio debe ser positivo."; return false;
            }
            if (EditingProduct.Stock < 0)
            {
                message = "Stock no puede ser negativo."; return false;
            }
            if (EditingProduct.CategoryId <= 0)
            {
                message = "Categoría es obligatoria."; return false;
            }
            if (EditingProduct.ExpirationDate.Date < DateTime.Today)
            {
                message = "Fecha de vencimiento no puede ser anterior a la actual."; return false;
            }
            message = string.Empty;
            return true;
        }

        private void Save()
        {
            if (!Validate(out var msg))
            {
                ValidationMessage = msg;
                return;
            }
            try
            {
                if (EditingProduct.ProductId == 0)
                {
                    var newId = _service.CreateProduct(EditingProduct);
                    EditingProduct.ProductId = newId;
                    MessageBox.Show("Producto creado", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _service.UpdateProduct(EditingProduct);
                    MessageBox.Show("Producto actualizado", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Delete()
        {
            if (SelectedProduct == null) { MessageBox.Show("Seleccione un producto para eliminar."); return; }
            var res = MessageBox.Show($"¿Eliminar '{SelectedProduct.Name}'?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (res != MessageBoxResult.Yes) return;
            try
            {
                _service.DeleteProduct(SelectedProduct.ProductId);
                MessageBox.Show("Producto eliminado", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string? prop) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}
