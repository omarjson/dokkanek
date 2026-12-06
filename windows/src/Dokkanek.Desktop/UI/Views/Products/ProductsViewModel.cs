using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dokkanek.Desktop.Services.Interfaces;
using Dokkanek.Desktop.UI.Dialogs;

namespace Dokkanek.Desktop.UI.Views.Products
{
    public class ProductsViewModel : ObservableObject
    {
        private readonly IProductService _svc;
        private readonly ISessionService _session;

        private string _searchText;
        public string SearchText
        {
            get { return _searchText; }
            set { SetProperty(ref _searchText, value); }
        }

        private ObservableCollection<object> _items = new ObservableCollection<object>();
        public ObservableCollection<object> Items
        {
            get { return _items; }
            set { SetProperty(ref _items, value); }
        }

        public ICommand RefreshCommand { get; private set; }
        public ICommand NewCommand { get; private set; }

        public ProductsViewModel(IProductService svc, ISessionService session)
        {
            _svc = svc;
            _session = session;
            RefreshCommand = new RelayCommand(Refresh);
            NewCommand = new RelayCommand(New);
        }

        private void New()
        {
            var name = new FormField { Label = "الاسم", Required = true };
            var salePrice = new FormField { Label = "سعر البيع", Required = true, IsNumber = true };
            var costPrice = new FormField { Label = "سعر التكلفة", IsNumber = true };
            var quantity = new FormField { Label = "الكمية الافتتاحية", IsNumber = true };
            var minQuantity = new FormField { Label = "الحد الأدنى", IsNumber = true, Value = "5" };
            var sku = new FormField { Label = "الرمز SKU" };
            var barcode = new FormField { Label = "الباركود" };
            if (!FormDialog.ShowForm("صنف جديد", new[] { name, salePrice, costPrice, quantity, minQuantity, sku, barcode })) { return; }
            try
            {
                _svc.Create(name.Value.Trim(), salePrice.Number, costPrice.Number, 0, quantity.Number,
                    sku.Value.Trim(), barcode.Value.Trim(), null, null, minQuantity.Number, false,
                    _session != null ? _session.Actor : null);
                Refresh();
            }
            catch (Exception ex) { FormDialog.ShowError(ex.Message); }
        }

        private void Refresh()
        {
            var list = new ObservableCollection<object>();
            try
            {
                var rows = _svc != null ? _svc.Search(SearchText ?? "", 50) : null;
                if (rows != null)
                {
                    foreach (var r in rows) { list.Add(new { Name = r.Name, Note = r.SalePrice.ToString() }); }
                }
            }
            catch { }
            Items = list;
        }
    }
}
