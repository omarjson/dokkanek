using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dokkanek.Desktop.Services.Interfaces;

namespace Dokkanek.Desktop.UI.Views.Closing
{
    public class ClosingViewModel : ObservableObject
    {
        private readonly IShiftService _svc;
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

        public ClosingViewModel(IShiftService svc, ISessionService session)
        {
            _svc = svc;
            _session = session;
            RefreshCommand = new RelayCommand(Refresh);
        }

        private void Refresh()
        {
            var list = new ObservableCollection<object>();
            try
            {
                var open = _svc != null ? _svc.GetOpen() : null;
                if (open != null)
                {
                    list.Add(new
                    {
                        Name = "وردية مفتوحة منذ " + open.OpenedAt.ToString("g"),
                        Note = "المتوقع " + _svc.ExpectedForOpen().ToString("F2") + " د.ل (رصيد افتتاحي " + open.Opening.ToString("F2") + ")"
                    });
                }
            }
            catch { }
            Items = list;
        }
    }
}
