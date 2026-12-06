using System;
using System.Globalization;
using System.Threading;
using System.Windows;
using Dokkanek.Desktop.Data;
using Dokkanek.Desktop.Data.Repositories;
using Dokkanek.Desktop.Services;
using Dokkanek.Desktop.Services.Interfaces;
using Dokkanek.Desktop.UI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Dokkanek.Desktop
{
    public partial class App : Application
    {
        private static Mutex _mutex;
        private IHost _host;

        public static IServiceProvider Services { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            // Single-instance guard stub (TODO: focus existing window via named pipe).
            bool created;
            _mutex = new Mutex(true, "DokkanekDesktopSingleInstance", out created);
            if (!created)
            {
                MessageBox.Show("البرنامج يعمل بالفعل.", "دكّانك",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                Shutdown();
                return;
            }

            var ci = new CultureInfo("ar-LY");
            Thread.CurrentThread.CurrentCulture = ci;
            Thread.CurrentThread.CurrentUICulture = ci;
            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(System.Windows.Markup.XmlLanguage.GetLanguage("ar-LY")));

            DispatcherUnhandledException += OnUnhandled;

            try
            {
                // Create the schema and seed the first-run admin/branch/settings.
                // Both steps are idempotent: the seed only runs when "User" is empty.
                Seed.Run();
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر تهيئة قاعدة البيانات:\n" + ex.Message,
                    "دكّانك — خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
                return;
            }

            _host = Host.CreateDefaultBuilder()
                .ConfigureServices(ConfigureServices)
                .Build();
            Services = _host.Services;

            ApplyBrandColor();
            base.OnStartup(e);
        }

        private void ConfigureServices(HostBuilderContext ctx, IServiceCollection s)
        {
            string cs = Db.ConnectionString;

            // ---- Data layer: SQLite row repositories (one instance each;
            // every call opens its own short-lived connection) ----
            s.AddSingleton<IAuditRepository>(new AuditRowRepository(cs));
            s.AddSingleton<IUserRepository>(new UserRowRepository(cs));
            s.AddSingleton<IBranchRepository>(new BranchRowRepository(cs));
            s.AddSingleton<IProductRepository>(new ProductRowRepository(cs));
            s.AddSingleton<ISaleRepository>(new SaleRowRepository(cs));
            s.AddSingleton<ICustomerRepository>(new CustomerRowRepository(cs));
            s.AddSingleton<ISupplierRepository>(new SupplierRowRepository(cs));
            s.AddSingleton<IStockMoveRepository>(new StockMoveRowRepository(cs));
            s.AddSingleton<IPaymentRepository>(new PaymentRowRepository(cs));
            s.AddSingleton<IPurchaseRepository>(new PurchaseRowRepository(cs));
            s.AddSingleton<IExpenseRepository>(new ExpenseRowRepository(cs));
            s.AddSingleton<IShiftRepository>(new ShiftRowRepository(cs));
            s.AddSingleton<IStocktakeRepository>(new StocktakeRowRepository(cs));
            s.AddSingleton<IReturnRepository>(new ReturnRowRepository(cs));
            s.AddSingleton<ICourierRepository>(new CourierRowRepository(cs));
            s.AddSingleton<IEmployeeRepository>(new EmployeeRowRepository(cs));
            s.AddSingleton<ITicketRepository>(new TicketRowRepository(cs));
            s.AddSingleton<INotificationRepository>(new NotificationRowRepository(cs));
            s.AddSingleton<ISettingsStore>(new SettingsStoreAdapter(cs));
            s.AddSingleton<IBranchStore>(new BranchStoreAdapter(cs));
            s.AddSingleton<IWarehouseStore>(new WarehouseStoreAdapter(cs));
            s.AddSingleton(new OutboxRepository(cs));

            // A unit of work owns one connection, so it is transient and every
            // mutation service below that uses it is transient too.
            s.AddTransient<IUnitOfWork>(sp => new SqliteUnitOfWork(cs));

            // ---- UI-owned adapters ----
            s.AddSingleton<ISessionService, SessionService>();
            s.AddSingleton<ISyncService, OutboxSyncService>();

            // ---- Domain services ----
            s.AddSingleton<IPermissionService, PermissionService>();
            s.AddSingleton<IModuleService, ModuleService>();
            s.AddSingleton<IFormatting, Formatting>();
            s.AddSingleton<IPrintService, PrintService>();
            s.AddSingleton<IUpdateService, UpdateService>();
            s.AddSingleton<IBackupService, BackupService>();
            s.AddSingleton<IAuditService, AuditService>();
            s.AddSingleton<IAuthService, AuthService>();
            s.AddSingleton<ISettingsService, SettingsService>();
            s.AddSingleton<INotificationService, NotificationService>();
            s.AddSingleton<IUserService, UserService>();
            s.AddSingleton<IBranchService, BranchService>();

            s.AddTransient<ICustomerService, CustomerService>();
            s.AddTransient<IDeliveryService, DeliveryService>();
            s.AddTransient<IEmployeeService, EmployeeService>();
            s.AddTransient<IExpenseService, ExpenseService>();
            s.AddTransient<IMaintenanceService, MaintenanceService>();
            s.AddTransient<IPaymentService, PaymentService>();
            s.AddTransient<IProductService, ProductService>();
            s.AddTransient<IPurchaseService, PurchaseService>();
            s.AddTransient<IReturnService, ReturnService>();
            s.AddTransient<ISaleService, SaleService>();
            s.AddTransient<IShiftService, ShiftService>();
            s.AddTransient<IStocktakeService, StocktakeService>();
            s.AddTransient<ISupplierService, SupplierService>();
            s.AddTransient<ITransferService, TransferService>();

            // ---- View models ----
            s.AddTransient<MainWindowViewModel>();
            s.AddTransient<UI.Views.Dashboard.DashboardViewModel>(sp =>
                new UI.Views.Dashboard.DashboardViewModel(
                    sp.GetRequiredService<ISaleService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Pos.PosViewModel>(sp =>
                new UI.Views.Pos.PosViewModel(
                    sp.GetRequiredService<ISaleService>(), sp.GetRequiredService<IProductService>(),
                    sp.GetRequiredService<IAuthService>(), sp.GetRequiredService<IPermissionService>(),
                    sp.GetRequiredService<ISessionService>(), sp.GetRequiredService<ISyncService>()));
            s.AddTransient<UI.Views.Sales.SalesViewModel>(sp =>
                new UI.Views.Sales.SalesViewModel(
                    sp.GetRequiredService<ISaleService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Customers.CustomersViewModel>(sp =>
                new UI.Views.Customers.CustomersViewModel(
                    sp.GetRequiredService<ICustomerService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Products.ProductsViewModel>(sp =>
                new UI.Views.Products.ProductsViewModel(
                    sp.GetRequiredService<IProductService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Settings.SettingsViewModel>(sp =>
                new UI.Views.Settings.SettingsViewModel(
                    sp.GetRequiredService<ISettingsService>(), sp.GetRequiredService<IAuthService>(),
                    sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Login.LoginViewModel>(sp =>
                new UI.Views.Login.LoginViewModel(
                    sp.GetRequiredService<IAuthService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Setup.SetupViewModel>(sp =>
                new UI.Views.Setup.SetupViewModel(
                    sp.GetRequiredService<ISettingsService>(), sp.GetRequiredService<IBackupService>()));
            s.AddTransient<UI.Views.Terms.TermsViewModel>(sp =>
                new UI.Views.Terms.TermsViewModel(
                    sp.GetRequiredService<ISettingsService>(), sp.GetRequiredService<IAuditService>()));
            s.AddTransient<UI.Views.Privacy.PrivacyViewModel>(sp =>
                new UI.Views.Privacy.PrivacyViewModel(
                    sp.GetRequiredService<ISettingsService>(), sp.GetRequiredService<IAuditService>()));

            s.AddTransient<UI.Views.Audit.AuditViewModel>(sp =>
                new UI.Views.Audit.AuditViewModel(
                    sp.GetRequiredService<IAuditService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Closing.ClosingViewModel>(sp =>
                new UI.Views.Closing.ClosingViewModel(
                    sp.GetRequiredService<IShiftService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Delivery.DeliveryViewModel>(sp =>
                new UI.Views.Delivery.DeliveryViewModel(
                    sp.GetRequiredService<IDeliveryService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Employees.EmployeesViewModel>(sp =>
                new UI.Views.Employees.EmployeesViewModel(
                    sp.GetRequiredService<IEmployeeService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Expenses.ExpensesViewModel>(sp =>
                new UI.Views.Expenses.ExpensesViewModel(
                    sp.GetRequiredService<IExpenseService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Import.ImportViewModel>(sp =>
                new UI.Views.Import.ImportViewModel(
                    sp.GetRequiredService<IProductService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Maintenance.MaintenanceViewModel>(sp =>
                new UI.Views.Maintenance.MaintenanceViewModel(
                    sp.GetRequiredService<IMaintenanceService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.MyWork.MyWorkViewModel>(sp =>
                new UI.Views.MyWork.MyWorkViewModel(
                    sp.GetRequiredService<ISaleService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Notifications.NotificationsViewModel>(sp =>
                new UI.Views.Notifications.NotificationsViewModel(
                    sp.GetRequiredService<INotificationService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Permissions.PermissionsViewModel>(sp =>
                new UI.Views.Permissions.PermissionsViewModel(
                    sp.GetRequiredService<IPermissionService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Reports.ReportsViewModel>(sp =>
                new UI.Views.Reports.ReportsViewModel(
                    sp.GetRequiredService<ISaleService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Returns.ReturnsViewModel>(sp =>
                new UI.Views.Returns.ReturnsViewModel(
                    sp.GetRequiredService<ISaleService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Shifts.ShiftsViewModel>(sp =>
                new UI.Views.Shifts.ShiftsViewModel(
                    sp.GetRequiredService<IShiftService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Stickers.StickersViewModel>(sp =>
                new UI.Views.Stickers.StickersViewModel(
                    sp.GetRequiredService<IProductService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Stocktake.StocktakeViewModel>(sp =>
                new UI.Views.Stocktake.StocktakeViewModel(
                    sp.GetRequiredService<IStocktakeService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Suppliers.SuppliersViewModel>(sp =>
                new UI.Views.Suppliers.SuppliersViewModel(
                    sp.GetRequiredService<ISupplierService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Transfers.TransfersViewModel>(sp =>
                new UI.Views.Transfers.TransfersViewModel(
                    sp.GetRequiredService<IProductService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Users.UsersViewModel>(sp =>
                new UI.Views.Users.UsersViewModel(
                    sp.GetRequiredService<IUserService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Branches.BranchesViewModel>(sp =>
                new UI.Views.Branches.BranchesViewModel(
                    sp.GetRequiredService<IBranchService>(), sp.GetRequiredService<ISessionService>()));
            s.AddTransient<UI.Views.Developers.DevelopersViewModel>(sp =>
                new UI.Views.Developers.DevelopersViewModel(
                    sp.GetRequiredService<ISettingsService>(), sp.GetRequiredService<IBackupService>()));
        }

        private void ApplyBrandColor()
        {
            try
            {
                var settings = (ISettingsService)Services.GetService(typeof(ISettingsService));
                string hex = settings != null ? settings.Get("primary_color", "#0d6efd") : "#0d6efd";
                var brush = new System.Windows.Media.SolidColorBrush(
                    (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(hex));
                Resources["BrandBrush"] = brush;
            }
            catch { /* keep Theme.xaml default */ }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            if (_host != null)
            {
                try { _host.Dispose(); } catch { }
                _host = null;
            }
            base.OnExit(e);
        }

        private void OnUnhandled(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            try
            {
                var audit = Services != null
                    ? (IAuditService)Services.GetService(typeof(IAuditService)) : null;
                if (audit != null)
                {
                    audit.Log("APP_CRASH", "App", "", e.Exception != null ? e.Exception.Message : "unknown", "", null);
                }
            }
            catch { }
            MessageBox.Show("حدث خطأ غير متوقع. تم تسجيله في سجل الأمن.\n" + e.Exception.Message,
                "دكّانك — خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }
    }
}
