using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dokkanek.Desktop.Services.Interfaces;
using Dokkanek.Desktop.UI.Dialogs;

namespace Dokkanek.Desktop.UI.Views.Expenses
{
    public class ExpensesViewModel : ObservableObject
    {
        private readonly IExpenseService _svc;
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

        public ExpensesViewModel(IExpenseService svc, ISessionService session)
        {
            _svc = svc;
            _session = session;
            RefreshCommand = new RelayCommand(Refresh);
            NewCommand = new RelayCommand(New);
        }

        private void New()
        {
            var title = new FormField { Label = "البيان", Required = true };
            var amount = new FormField { Label = "المبلغ", Required = true, IsNumber = true };
            var note = new FormField { Label = "ملاحظة" };
            if (!FormDialog.ShowForm("مصروف جديد", new[] { title, amount, note })) { return; }
            try
            {
                _svc.Create(title.Value.Trim(), amount.Number, note.Value, _session != null ? _session.Actor : null);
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
                        if (!string.IsNullOrEmpty(SearchText) && r.Title != null && !r.Title.Contains(SearchText)) { continue; }
                        list.Add(new { Name = r.Title, Note = r.Amount.ToString("F2") + " د.ل" });
                    }
                }
            }
            catch { }
            Items = list;
        }
    }
}
