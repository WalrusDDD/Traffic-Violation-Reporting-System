using System;
using System.Collections.Generic;
using System.Linq;
using Traffic_Violation_Reporting_System;

namespace TrafficViolationReporting
{
    public class AccountManager
    {
        private List<User> users = new List<User>();
        private int nextId = 1;
        private FileHandler fileHandler;

        public AccountManager(FileHandler fileHandler)
        {
            this.fileHandler = fileHandler;
        }

        public int Count => users.Count;

        public void Load(AppData data)
        {
            users = fileHandler.LoadAccounts(data);
            nextId = users.Count == 0 ? 1 : users.Max(u => u.Id) + 1;
        }

        public void Save()
        {
            fileHandler.SaveAccounts(users);
        }

        public int GenerateId()
        {
            return nextId++;
        }

        public void Add(User user)
        {
            users.Add(user);
            Save();
        }
        public bool LoginIdExists(UserRole role, string loginId)
        {
            return users.Any(u => u.Role == role
                               && string.Equals(u.LoginId, loginId, StringComparison.OrdinalIgnoreCase));
        }
        public User? Authenticate(UserRole role, string loginId, string password)
        {
            User? user = users.FirstOrDefault(u => u.Role == role
                && string.Equals(u.LoginId, loginId, StringComparison.OrdinalIgnoreCase));
            if (user != null && user.CheckPassword(password)) return user;
            return null;
        }

        public List<User> GetAll()
        {
            return users.OrderBy(u => u.Role).ThenBy(u => u.GetName()).ToList();
        }

        public List<User> GetByRole(UserRole role)
        {
            return users.Where(u => u.Role == role).OrderBy(u => u.GetName()).ToList();
        }
    }
}
