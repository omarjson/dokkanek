using System;
using System.Windows;
using Dokkanek.Desktop.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Dokkanek.Desktop.UI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Resolve VM via DI when available; fallback to a default
            // session so the shell renders before backend wiring lands.
            try
            {
                if (App.Services != null)
                {
                    var vm = App.Services.GetService<MainWindowViewModel>();
                    if (vm != null)
                    {
                        DataContext = vm;
                        vm.NavigateTo("Dashboard");
                        return;
                    }
                }
            }
            catch { }
            var fallback = new MainWindowViewModel(new SessionService());
            DataContext = fallback;
            fallback.NavigateTo("Dashboard");
        }
    }
}
