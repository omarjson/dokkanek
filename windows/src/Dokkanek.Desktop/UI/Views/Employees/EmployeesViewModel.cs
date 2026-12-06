using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dokkanek.Desktop.Services.Interfaces;
using Dokkanek.Desktop.UI.Dialogs;

namespace Dokkanek.Desktop.UI.Views.Employees
{
    public class EmployeesViewModel : ObservableObject
    {
        private readonly IEmployeeService _svc;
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

        public EmployeesViewModel(IEmployeeService svc, ISessionService session)
        {
            _svc = svc;
            _session = session;
            RefreshCommand = new RelayCommand(Refresh);
            NewCommand = new RelayCommand(New);
        }

        private void New()
        {
            var name = new FormField { Label = "الاسم", Required = true };
            var phone = new FormField { Label = "الهاتف" };
            var title = new FormField { Label = "الوظيفة" };
            var salary = new FormField { Label = "الراتب", IsNumber = true };
            var commission = new FormField { Label = "نسبة العمولة %", IsNumber = true };
            if (!FormDialog.ShowForm("موظف جديد", new[] { name, phone, title, salary, commission })) { return; }
            try
            {
                _svc.Create(name.Value.Trim(), phone.Value, title.Value, salary.Number, commission.Number,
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
                var rows = _svc != null ? _svc.List(_session != null ? _session.Actor : null) : null;
                if (rows != null)
                {
                    foreach (var r in rows)
                    {
                        if (!string.IsNullOrEmpty(SearchText) && r.Name != null && !r.Name.Contains(SearchText)) { continue; }
                        list.Add(new { Name = r.Name, Note = r.Title + " · " + r.Salary.ToString("F2") });
                    }
                }
            }
            catch { }
            Items = list;
        }
    }
}
