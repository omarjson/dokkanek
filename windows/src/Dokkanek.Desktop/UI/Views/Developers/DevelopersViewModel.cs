using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dokkanek.Desktop.Services.Interfaces;

namespace Dokkanek.Desktop.UI.Views.Developers
{
    // صفحة المطورين: حالة الربط (مفتاح API والواتساب) من الإعدادات،
    // وعدد النسخ الاحتياطية المحلية. لا تعرض بيانات تجارية.
    public class DevelopersViewModel : ObservableObject
    {
        private readonly ISettingsService _settings;
        private readonly IBackupService _backup;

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

        public DevelopersViewModel(ISettingsService settings, IBackupService backup)
        {
            _settings = settings;
            _backup = backup;
            RefreshCommand = new RelayCommand(Refresh);
            Refresh();
        }

        private void Refresh()
        {
            var list = new ObservableCollection<object>();
            try
            {
                string apiKey = _settings != null ? _settings.Get("api_key", "") : "";
                string waEnabled = _settings != null ? _settings.Get("wa_enabled", "") : "";
                string waEndpoint = _settings != null ? _settings.Get("wa_endpoint", "") : "";
                string store = _settings != null ? _settings.Get("store_name", "دكّانك") : "دكّانك";

                int backups = 0;
                try { backups = _backup != null && _backup.ListBackups() != null ? _backup.ListBackups().Count : 0; }
                catch { }

                Add(list, "مفتاح API", string.IsNullOrWhiteSpace(apiKey)
                    ? "غير مضبوط — يُنشأ من صفحة المطورين في الويب"
                    : "مضبوط (ترويسة x-api-key)");
                Add(list, "ربط واتساب", waEnabled == "1" && !string.IsNullOrWhiteSpace(waEndpoint)
                    ? "مفعّل"
                    : "غير مفعّل — لا تُرسل إشعارات");
                Add(list, "النسخ الاحتياطية", backups + " نسخة محلية");
                Add(list, "المتجر", store);
            }
            catch { }
            Items = list;
        }

        private void Add(ObservableCollection<object> list, string name, string note)
        {
            if (!string.IsNullOrEmpty(SearchText) &&
                name != null && name.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) < 0)
            {
                return;
            }
            list.Add(new { Name = name, Note = note });
        }
    }
}
