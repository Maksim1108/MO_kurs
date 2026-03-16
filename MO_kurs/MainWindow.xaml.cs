using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MO_kurs
{
    public partial class MainWindow : Window
    {
        Context db;

        public MainWindow()
        {
            InitializeComponent();
            db = new Context();
            db.Database.EnsureCreated();
            EnsureInitialData();
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            HelpWindow help = new HelpWindow
            {
                Owner = this
            };
            help.ShowDialog();
        }

        private void EnsureInitialData()
        {
            bool changed = false;
            if (!db.Accounts.Any(a => a.Login == "admin"))
            {
                db.Accounts.Add(new Account { Login = "admin", Password = "admin", Role = UserRole.Admin });
                changed = true;
            }
            if (!db.Accounts.Any(a => a.Login == "user"))
            {
                db.Accounts.Add(new Account { Login = "user", Password = "user", Role = UserRole.User });
                changed = true;
            }

            if (!db.Methods.Any(m => m.Name == "Метод Бокса"))
            {
                db.Methods.Add(new Method { Name = "Метод Бокса" });
                changed = true;
            }
            if (!db.Methods.Any(m => m.Name == "Симплекс-метод"))
            {
                db.Methods.Add(new Method { Name = "Симплекс-метод" });
                changed = true;
            }
            if (!db.Methods.Any(m => m.Name == "Метод сканирования"))
            {
                db.Methods.Add(new Method { Name = "Метод сканирования" });
                changed = true;
            }

            var methodsToRemove = db.Methods.Where(m =>
                m.Name == "Метод золотого сечения" ||
                m.Name == "Метод равномерного поиска").ToList();
            if (methodsToRemove.Any())
            {
                db.Methods.RemoveRange(methodsToRemove);
                changed = true;
            }

            string variantNumber = "Вариант 10";
            var existingVariant = db.Variants.FirstOrDefault(v => v.Number == variantNumber);

            string taskText = "Объектом оптимизации является химический реактор, в котором происходит образование целевого компонента." +
                "Реактор  оборудован  мешалкой и  двумя теплообменными устройствами: змеевиком и рубашкой." +
                "Необходимо определить температурные условия технологического процесса, обеспечивающие максимальную прибыль от реализации целевого компонента." +
                "Согласно эмпирической математической модели, количество  получаемого целевого компонента  Р ( кг) связано с параметрами процесса следующим образом:\r\n P = α *G*( (T1 – T2)^2 + β * 1 / H * (T1+ T2 -  γ *N)^2),\r\nгде      α, β, γ     - нормирующие множители, равные 1;\r\n             G     -      количество   реакционной массы ( 1кг );\r\n             H      -         давление в реакторе ( 9 Кпа);\r\n             N      -        скорость вращения мешалки ( 10 об/c );\r\n             Т1, Т2 -     температуры в теплообменных устройствах (°C).\r\n  Регламентом  установлено, что температура в змеевике может изменяться в диапазоне от -2 до   15 °C,   в рубашке -  от -2 до 12 °C.  Кроме того, должно выполняться условие  T1+ T2  ≤   12°C.\r\nПрибыль от реализации  1 кг целевого компонента составляет 100 у.е. Точность решения –0,0 1  °C\r\n";

            if (existingVariant == null)
            {
                db.Variants.Add(new Variant { Number = variantNumber, Task = taskText });
                changed = true;
            }
            else if (existingVariant.Task != taskText)
            {
                existingVariant.Task = taskText;
                changed = true;
            }

            var oldVariant18 = db.Variants.FirstOrDefault(v => v.Number == "Вариант 18");
            if (oldVariant18 != null)
            {
                db.Variants.Remove(oldVariant18);
                changed = true;
            }
            var oldVariant1 = db.Variants.FirstOrDefault(v => v.Number == "Вариант 1");
            if (oldVariant1 != null && variantNumber != "Вариант 1")
            {
                db.Variants.Remove(oldVariant1);
                changed = true;
            }

            if (changed)
            {
                db.SaveChanges();
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string login = textBox_login.Text;
            string password = passBox.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var account = db.Accounts.FirstOrDefault(acc => acc.Login == login && acc.Password == password);

            if (account == null)
            {
                MessageBox.Show("Неправильный логин или пароль.", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                UserRole selectedRoleInComboBox;
                if (comboBox.SelectedIndex == 0)
                {
                    selectedRoleInComboBox = UserRole.Admin;
                }
                else if (comboBox.SelectedIndex == 1)
                {
                    selectedRoleInComboBox = UserRole.User;
                }
                else
                {
                    MessageBox.Show("Пожалуйста, выберите роль.", "Ошибка выбора", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (account.Role == selectedRoleInComboBox)
                {
                    if (account.Role == UserRole.Admin)
                    {
                        WinAdmin adminWindow = new WinAdmin();
                        adminWindow.Show();
                    }
                    else
                    {
                        WinUser userWindow = new WinUser();
                        userWindow.Show();
                    }
                    this.Close();
                }
                else
                {
                    MessageBox.Show($"Доступ запрещен. Ваша роль '{account.Role}', а вы пытаетесь войти как '{selectedRoleInComboBox}'.", "Доступ запрещен", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
    }
}