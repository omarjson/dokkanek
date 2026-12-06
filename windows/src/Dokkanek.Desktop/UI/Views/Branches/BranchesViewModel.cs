using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dokkanek.Desktop.Services.Interfaces;
using Dokkanek.Desktop.UI.Dialogs;

namespace Dokkanek.Desktop.UI.Views.Branches
{
    public class BranchesViewModel : ObservableObject
    {
        private readonly IBranchService _svc;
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

        public BranchesViewModel(IBranchService svc, ISessionService session)
        {
            _svc = svc;
            _session = session;
            RefreshCommand = new RelayCommand(Refresh);
            NewCommand = new RelayCommand(New);
        }

        private void New()
        {
            var name = new FormField { Label = "اسم الفرع", Required = true };
            var city = new FormField { Label = "المدينة" };
            var phone = new FormField { Label = "الهاتف" };
            if (!FormDialog.ShowForm("فرع جديد", new[] { name, city, phone })) { return; }
            try
            {
                _svc.Create(name.Value.Trim(), city.Value, phone.Value, _session != null ? _session.Actor : null);
                Refresh();
            }
            catch (Exception ex) { FormDialog.ShowError(ex.Message); }
        }

        private void Refresh()
        {
            var list = new ObservableCollection<object>();
            try
            {
                var rows = _svc != null ? _svc.List() : null;
                if (rows != null)
                {
                    foreach (var r in rows)
                    {
                        if (!string.IsNullOrEmpty(SearchText) && r.Name != null && !r.Name.Contains(SearchText)) { continue; }
                        list.Add(new { Name = r.Name, Note = r.City + " · " + r.Phone });
                    }
                }
            }
            catch { }
            Items = list;
        }
    }
}
