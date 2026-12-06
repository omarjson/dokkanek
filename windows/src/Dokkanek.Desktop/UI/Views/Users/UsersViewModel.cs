using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dokkanek.Desktop.Services.Interfaces;
using Dokkanek.Desktop.UI.Dialogs;

namespace Dokkanek.Desktop.UI.Views.Users
{
    public class UsersViewModel : ObservableObject
    {
        private readonly IUserService _svc;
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

        public UsersViewModel(IUserService svc, ISessionService session)
        {
            _svc = svc;
            _session = session;
            RefreshCommand = new RelayCommand(Refresh);
            NewCommand = new RelayCommand(New);
        }

        private void New()
        {
            var name = new FormField { Label = "الاسم" };
            var username = new FormField { Label = "اسم المستخدم", Required = true };
            var password = new FormField { Label = "كلمة المرور", Required = true, IsPassword = true };
            var role = new FormField { Label = "الدور (ADMIN/MANAGER/CASHIER/COURIER/TECHNICIAN)", Required = true, Value = "CASHIER" };
            if (!FormDialog.ShowForm("مستخدم جديد", new[] { name, username, password, role })) { return; }
            try
            {
                _svc.Create(name.Value, username.Value.Trim(), password.Value, role.Value.Trim().ToUpperInvariant(),
                    null, _session != null ? _session.Actor : null);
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
                        list.Add(new { Name = r.Name, Note = r.Username + " · " + r.Role + (r.Active ? "" : " · موقوف") });
                    }
                }
            }
            catch { }
            Items = list;
        }
    }
}
