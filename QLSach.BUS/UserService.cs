using QLSach.DAL;
using QLSach.DAL.Models;
using System;

namespace QLSach.BUS
{
    public class UserService
    {
        private readonly UserAccountDAL _dal = new UserAccountDAL();

        public UserAccount Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                throw new Exception("Vui lòng nhập tài khoản và mật khẩu.");

            var user = _dal.Login(username.Trim(), password.Trim());
            if (user == null) throw new Exception("Sai tên đăng nhập hoặc mật khẩu.");
            return user;
        }
    }
}
