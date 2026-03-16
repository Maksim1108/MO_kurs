using System.Linq;
using System.Windows;
using System.Windows.Controls;
// using MahApps.Metro.Controls; // УДАЛЕНО
using Microsoft.EntityFrameworkCore;

namespace MO_kurs
{
    public partial class WinAdmin : Window // ИЗМЕНЕНО
    {
        private Context db;

        public WinAdmin()
        {
            InitializeComponent();
            db = new Context();
            LoadData();
        }

        private void LoadData()
        {
            LoadUsers();
            LoadVariants();
        }

        private void LoadUsers()
        {
            UsersDataGrid.ItemsSource = db.Accounts.ToList();
        }

        private void LoadVariants()
        {
            VariantsDataGrid.ItemsSource = db.Variants.ToList();
        }

        private void AddUserButton_Click(object sender, RoutedEventArgs e)
        {
            UserEditDialog dialog = new UserEditDialog();
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
            {
                Account newUser = dialog.UserAccount;
                if (db.Accounts.Any(a => a.Login.ToLower() == newUser.Login.ToLower()))
                {
                    MessageBox.Show("Пользователь с таким логином уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                db.Accounts.Add(newUser);
                db.SaveChanges();
                LoadUsers();
            }
        }

        private void EditUserButton_Click(object sender, RoutedEventArgs e)
        {
            if (UsersDataGrid.SelectedItem is Account selectedUser)
            {
                Account userToEditCopy = new Account
                {
                    ID = selectedUser.ID,
                    Login = selectedUser.Login,
                    Password = "",
                    Role = selectedUser.Role
                };
                UserEditDialog dialog = new UserEditDialog(userToEditCopy);
                dialog.Owner = this;

                if (dialog.ShowDialog() == true)
                {
                    Account userToUpdate = db.Accounts.Find(selectedUser.ID);
                    if (userToUpdate != null)
                    {
                        if (userToUpdate.Login.ToLower() != dialog.UserAccount.Login.ToLower() &&
                            db.Accounts.Any(a => a.Login.ToLower() == dialog.UserAccount.Login.ToLower() && a.ID != userToUpdate.ID))
                        {
                            MessageBox.Show("Пользователь с таким новым логином уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        userToUpdate.Login = dialog.UserAccount.Login;
                        if (!string.IsNullOrWhiteSpace(dialog.UserAccount.Password))
                        {
                            userToUpdate.Password = dialog.UserAccount.Password;
                        }
                        userToUpdate.Role = dialog.UserAccount.Role;
                        db.SaveChanges();
                        LoadUsers();
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите пользователя для редактирования.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteUserButton_Click(object sender, RoutedEventArgs e)
        {
            if (UsersDataGrid.SelectedItem is Account selectedUser)
            {
                if (MessageBox.Show($"Вы уверены, что хотите удалить пользователя '{selectedUser.Login}'?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    if (selectedUser.Role == UserRole.Admin && db.Accounts.Count(a => a.Role == UserRole.Admin) <= 1)
                    {
                        MessageBox.Show("Нельзя удалить последнего администратора.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    db.Accounts.Remove(selectedUser);
                    db.SaveChanges();
                    LoadUsers();
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите пользователя для удаления.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void AddVariantButton_Click(object sender, RoutedEventArgs e)
        {
            VariantEditDialog dialog = new VariantEditDialog();
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
            {
                Variant newVariant = dialog.VariantData;
                if (db.Variants.Any(v => v.Number.ToLower() == newVariant.Number.ToLower()))
                {
                    MessageBox.Show("Вариант с таким номером уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                db.Variants.Add(newVariant);
                db.SaveChanges();
                LoadVariants();
            }
        }

        private void EditVariantButton_Click(object sender, RoutedEventArgs e)
        {
            if (VariantsDataGrid.SelectedItem is Variant selectedVariant)
            {
                Variant variantToEditCopy = new Variant
                {
                    ID = selectedVariant.ID,
                    Number = selectedVariant.Number,
                    Task = selectedVariant.Task
                };
                VariantEditDialog dialog = new VariantEditDialog(variantToEditCopy);
                dialog.Owner = this;
                if (dialog.ShowDialog() == true)
                {
                    Variant variantToUpdate = db.Variants.Find(selectedVariant.ID);
                    if (variantToUpdate != null)
                    {
                        if (variantToUpdate.Number.ToLower() != dialog.VariantData.Number.ToLower() &&
                           db.Variants.Any(v => v.Number.ToLower() == dialog.VariantData.Number.ToLower() && v.ID != variantToUpdate.ID))
                        {
                            MessageBox.Show("Вариант с таким новым номером уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                        variantToUpdate.Number = dialog.VariantData.Number;
                        variantToUpdate.Task = dialog.VariantData.Task;
                        db.SaveChanges();
                        LoadVariants();
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите вариант для редактирования.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteVariantButton_Click(object sender, RoutedEventArgs e)
        {
            if (VariantsDataGrid.SelectedItem is Variant selectedVariant)
            {
                if (MessageBox.Show($"Вы уверены, что хотите удалить вариант '{selectedVariant.Number}'?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    db.Variants.Remove(selectedVariant);
                    db.SaveChanges();
                    LoadVariants();
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите вариант для удаления.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow loginWindow = new MainWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}