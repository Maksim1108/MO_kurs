using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MO_kurs
{
    public partial class UserEditDialog : Window
    {
        public Account UserAccount { get; private set; }
        private bool _isEditMode;

        public UserEditDialog(Account account = null)
        {
            InitializeComponent();
            UserAccount = account ?? new Account();
            _isEditMode = (account != null);

            RoleComboBox.ItemsSource = Enum.GetValues(typeof(UserRole)).Cast<UserRole>();

            if (_isEditMode)
            {
                this.Title = "Редактировать пользователя";
                LoginTextBox.Text = UserAccount.Login;
                RoleComboBox.SelectedItem = UserAccount.Role;
                PasswordHintTextBlock.Visibility = Visibility.Visible;
            }
            else
            {
                this.Title = "Добавить пользователя";
                RoleComboBox.SelectedItem = UserRole.User;
                PasswordHintTextBlock.Visibility = Visibility.Collapsed;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginTextBox.Text))
            {
                MessageBox.Show("Логин не может быть пустым.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!_isEditMode && string.IsNullOrWhiteSpace(PasswordBoxElement.Password))
            {
                MessageBox.Show("Пароль не может быть пустым для нового пользователя.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            UserAccount.Login = LoginTextBox.Text;
            if (!string.IsNullOrWhiteSpace(PasswordBoxElement.Password))
            {
                UserAccount.Password = PasswordBoxElement.Password;
            }

            if (RoleComboBox.SelectedItem is UserRole selectedRole)
            {
                UserAccount.Role = selectedRole;
            }
            else
            {
                MessageBox.Show("Роль не выбрана или выбрана некорректно.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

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