using System;
using System.Collections.Generic;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;

namespace Dokkanek.Desktop.UI.Navigation
{
    // Maps a navigation key to its view + view model. The shell asks for a
    // view here instead of embedding views in XAML, so every screen receives
    // its DI-composed view model as DataContext.
    public static class ViewLocator
    {
        private sealed class Registration
        {
            public readonly Type View;
            public readonly Type ViewModel;

            public Registration(Type view, Type viewModel)
            {
                View = view;
                ViewModel = viewModel;
            }
        }

        private static readonly Dictionary<string, Registration> Map = Build();

        public static bool Exists(string key)
        {
            return key != null && Map.ContainsKey(key);
        }

        public static FrameworkElement Create(string key)
        {
            if (key == null)
            {
                return null;
            }
            Registration reg;
            if (!Map.TryGetValue(key, out reg))
            {
                return null;
            }
            FrameworkElement view = null;
            try
            {
                view = (FrameworkElement)Activator.CreateInstance(reg.View);
            }
            catch (Exception)
            {
                return null;
            }
            if (view != null && reg.ViewModel != null && App.Services != null)
            {
                try { view.DataContext = App.Services.GetService(reg.ViewModel); }
                catch (Exception) { }
            }
            return view;
        }

        private static Dictionary<string, Registration> Build()
        {
            Dictionary<string, Registration> map =
                new Dictionary<string, Registration>(StringComparer.OrdinalIgnoreCase);

            Add(map, "Dashboard", typeof(Views.Dashboard.DashboardView), typeof(Views.Dashboard.DashboardViewModel));
            Add(map, "Pos", typeof(Views.Pos.PosView), typeof(Views.Pos.PosViewModel));
            Add(map, "Sales", typeof(Views.Sales.SalesView), typeof(Views.Sales.SalesViewModel));
            Add(map, "Customers", typeof(Views.Customers.CustomersView), typeof(Views.Customers.CustomersViewModel));
            Add(map, "Products", typeof(Views.Products.ProductsView), typeof(Views.Products.ProductsViewModel));
            Add(map, "Stickers", typeof(Views.Stickers.StickersView), typeof(Views.Stickers.StickersViewModel));
            Add(map, "Stocktake", typeof(Views.Stocktake.StocktakeView), typeof(Views.Stocktake.StocktakeViewModel));
            Add(map, "Transfers", typeof(Views.Transfers.TransfersView), typeof(Views.Transfers.TransfersViewModel));
            Add(map, "Suppliers", typeof(Views.Suppliers.SuppliersView), typeof(Views.Suppliers.SuppliersViewModel));
            Add(map, "Expenses", typeof(Views.Expenses.ExpensesView), typeof(Views.Expenses.ExpensesViewModel));
            Add(map, "Returns", typeof(Views.Returns.ReturnsView), typeof(Views.Returns.ReturnsViewModel));
            Add(map, "Shifts", typeof(Views.Shifts.ShiftsView), typeof(Views.Shifts.ShiftsViewModel));
            Add(map, "Closing", typeof(Views.Closing.ClosingView), typeof(Views.Closing.ClosingViewModel));
            Add(map, "Delivery", typeof(Views.Delivery.DeliveryView), typeof(Views.Delivery.DeliveryViewModel));
            Add(map, "Maintenance", typeof(Views.Maintenance.MaintenanceView), typeof(Views.Maintenance.MaintenanceViewModel));
            Add(map, "MyWork", typeof(Views.MyWork.MyWorkView), typeof(Views.MyWork.MyWorkViewModel));
            Add(map, "Import", typeof(Views.Import.ImportView), typeof(Views.Import.ImportViewModel));
            Add(map, "Reports", typeof(Views.Reports.ReportsView), typeof(Views.Reports.ReportsViewModel));
            Add(map, "Developers", typeof(Views.Developers.DevelopersView), typeof(Views.Developers.DevelopersViewModel));
            Add(map, "Employees", typeof(Views.Employees.EmployeesView), typeof(Views.Employees.EmployeesViewModel));
            Add(map, "Branches", typeof(Views.Branches.BranchesView), typeof(Views.Branches.BranchesViewModel));
            Add(map, "Users", typeof(Views.Users.UsersView), typeof(Views.Users.UsersViewModel));
            Add(map, "Permissions", typeof(Views.Permissions.PermissionsView), typeof(Views.Permissions.PermissionsViewModel));
            Add(map, "Notifications", typeof(Views.Notifications.NotificationsView), typeof(Views.Notifications.NotificationsViewModel));
            Add(map, "Audit", typeof(Views.Audit.AuditView), typeof(Views.Audit.AuditViewModel));
            Add(map, "Settings", typeof(Views.Settings.SettingsView), typeof(Views.Settings.SettingsViewModel));
            Add(map, "Login", typeof(Views.Login.LoginView), typeof(Views.Login.LoginViewModel));
            Add(map, "Setup", typeof(Views.Setup.SetupView), typeof(Views.Setup.SetupViewModel));
            Add(map, "Terms", typeof(Views.Terms.TermsView), typeof(Views.Terms.TermsViewModel));
            Add(map, "Privacy", typeof(Views.Privacy.PrivacyView), typeof(Views.Privacy.PrivacyViewModel));

            return map;
        }

        private static void Add(Dictionary<string, Registration> map, string key, Type view, Type viewModel)
        {
            map[key] = new Registration(view, viewModel);
        }
    }
}
