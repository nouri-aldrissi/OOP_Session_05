using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_OOP05.All_Interface
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        private readonly Dictionary<string, (string Password, string Role)> users = new()
    {
        { "admin", ("1234", "Administrator") },
        { "user", ("2020", "User") }
    };

        public bool AuthenticateUser(string username, string password)
        {
            return users.ContainsKey(username) && users[username].Password == password;
        }

        public bool AuthorizeUser(string username, string role)
        {
            return users.ContainsKey(username) && users[username].Role == role;
        }
    }

}
