using System.Windows;

namespace MO_kurs
{
    public partial class VariantEditDialog : Window
    {
        public Variant VariantData { get; private set; }
        private bool _isEditMode;

        public VariantEditDialog(Variant variant = null)
        {
            InitializeComponent();
            VariantData = variant ?? new Variant();
            _isEditMode = (variant != null);

            if (_isEditMode)
            {
                this.Title = "Редактировать вариант";
                NumberTextBox.Text = VariantData.Number;
                TaskTextBox.Text = VariantData.Task;
            }
            else
            {
                this.Title = "Добавить вариант";
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NumberTextBox.Text))
            {
                MessageBox.Show("Номер варианта не может быть пустым.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(TaskTextBox.Text))
            {
                MessageBox.Show("Текст задачи не может быть пустым.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            VariantData.Number = NumberTextBox.Text;
            VariantData.Task = TaskTextBox.Text;

            this.DialogResult = true;
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}