using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Dokkanek.Desktop.UI.Dialogs
{
    // حقل واحد في نموذج "جديد": نص حر، أو رقم يُحوَّل قبل الحفظ.
    public class FormField : INotifyPropertyChanged
    {
        private string _value = "";

        public string Label { get; set; }
        public bool Required { get; set; }
        public bool IsNumber { get; set; }
        public bool IsPassword { get; set; }
        public bool IsPlainText { get { return !IsPassword; } }
        public double Number { get; set; }

        public string Value
        {
            get { return _value; }
            set
            {
                _value = value ?? "";
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("Value"));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    // نموذج إدخال صغير: يفتح كنافذة مستقلة ويعيد true عند الحفظ.
    public partial class FormDialog : Window
    {
        private readonly List<FormField> _fields;

        public FormDialog(string title, IList<FormField> fields)
        {
            InitializeComponent();
            _fields = fields != null ? new List<FormField>(fields) : new List<FormField>();
            Title = title ?? "جديد";
            TitleText.Text = Title;
            FieldsList.ItemsSource = _fields;
        }

        public static bool ShowForm(string title, IList<FormField> fields)
        {
            FormDialog dialog = new FormDialog(title, fields);
            Window main = Application.Current != null ? Application.Current.MainWindow : null;
            if (main != null && main.IsLoaded && !ReferenceEquals(main, dialog))
            {
                dialog.Owner = main;
            }
            return dialog.ShowDialog() == true;
        }

        public static void ShowError(string message)
        {
            MessageBox.Show(message ?? "تعذر الحفظ", "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            foreach (FormField f in _fields)
            {
                if (f.Required && string.IsNullOrWhiteSpace(f.Value))
                {
                    MessageBox.Show(this, "الحقل مطلوب: " + f.Label, "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (f.IsNumber)
                {
                    double n;
                    if (!TryNumber(f.Value, out n))
                    {
                        MessageBox.Show(this, "قيمة غير صحيحة: " + f.Label, "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    f.Number = n;
                }
            }
            DialogResult = true;
        }

        private void Password_Changed(object sender, RoutedEventArgs e)
        {
            PasswordBox box = sender as PasswordBox;
            FormField field = box != null ? box.DataContext as FormField : null;
            if (field != null && field.Value != box.Password)
            {
                field.Value = box.Password;
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private static bool TryNumber(string text, out double value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text))
            {
                return true;
            }
            text = text.Trim();
            if (double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
            {
                return true;
            }
            return double.TryParse(text, NumberStyles.Any, CultureInfo.CurrentCulture, out value);
        }
    }
}
