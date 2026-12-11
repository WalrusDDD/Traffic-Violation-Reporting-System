using System;
using System.Security.Cryptography;
using System.Text;
using Traffic_Violation_Reporting_System;

namespace TrafficViolationReporting
{
    public abstract class User
    {
        protected int userId;
        protected string name;
        protected string loginId;
        protected string passwordHash;
        protected bool isActive;
        protected AppData data;

        protected User(int userId, string name, string loginId, string passwordHash,
                       bool isActive, AppData data)
        {
            this.userId = userId;
            this.name = name;
            this.loginId = loginId;
            this.passwordHash = passwordHash;
            this.isActive = isActive;
            this.data = data;
        }

        public int Id => userId;
        public string LoginId => loginId;
        public string PasswordHash => passwordHash;
        public bool IsActive => isActive;

        public string GetName()
        {
            return name;
        }
        public abstract UserRole Role { get; }

        public abstract string GetExtra();

        public abstract void ShowMenu();

        public void SetActive(bool active)
        {
            isActive = active;
        }

        public void SetPassword(string newPlainPassword)
        {
            passwordHash = HashPassword(newPlainPassword);
        }

        public bool CheckPassword(string password)
        {
            return passwordHash == HashPassword(password);
        }

        public static string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }

        public void ChangePassword()
        {
            ConsoleUI.Header("CHANGE PASSWORD");
            string current = ConsoleUI.ReadPassword("Current password: ");
            if (!CheckPassword(current))
            {
                Console.WriteLine();
                Console.WriteLine("  Wrong current password.");
                ConsoleUI.Pause();
                return;
            }

            string newPassword = ConsoleUI.ReadNewPassword();
            SetPassword(newPassword);
            data.Accounts.Save();
            Console.WriteLine();
            Console.WriteLine("  Password changed.");
            ConsoleUI.Pause();
        }
    }
}
