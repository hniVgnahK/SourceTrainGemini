using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using Test.Models;

namespace Test.Providers
{
    public class CustomRoleProvider : RoleProvider
    {
        public override string[] GetRolesForUser(string username)
        {
            using (var db = new Model1())
            {
                var user = db.Users.FirstOrDefault(u => u.username == username);
                if (user != null && !string.IsNullOrEmpty(user.role))
                {
                    return new string[] { user.role };
                }
            }
            return new string[] { };
        }

        public override bool IsUserInRole(string username, string roleName)
        {
            using (var db = new Model1())
            {
                var user = db.Users.FirstOrDefault(u => u.username == username);
                if (user != null)
                {
                    return user.role == roleName;
                }
            }
            return false;
        }

        // Các method còn lại nếu bạn chưa cần thì có thể throw NotImplementedException
        public override void AddUsersToRoles(string[] usernames, string[] roleNames)
            => throw new NotImplementedException();

        public override string ApplicationName { get; set; }

        public override void CreateRole(string roleName)
            => throw new NotImplementedException();

        public override bool DeleteRole(string roleName, bool throwOnPopulatedRole)
            => throw new NotImplementedException();

        public override string[] FindUsersInRole(string roleName, string usernameToMatch)
            => throw new NotImplementedException();

        public override string[] GetAllRoles()
            => throw new NotImplementedException();

        public override string[] GetUsersInRole(string roleName)
            => throw new NotImplementedException();

        public override void RemoveUsersFromRoles(string[] usernames, string[] roleNames)
            => throw new NotImplementedException();

        public override bool RoleExists(string roleName)
            => throw new NotImplementedException();
    }
}