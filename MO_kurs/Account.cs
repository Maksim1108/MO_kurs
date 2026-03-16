using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MO_kurs
{
    public enum UserRole
    {
        User,
        Admin
    }

    public class Account
    {
        public int ID { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; set; }

        public Account()
        {
            Login = string.Empty;
            Password = string.Empty;
            Role = UserRole.User;
        }

        public Account(string login, string password, UserRole role = UserRole.User)
        {
            this.Login = login;
            this.Password = password;
            this.Role = role;
        }

        
    }
}