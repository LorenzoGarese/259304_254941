using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Classes
{
    public class UserSession
    {
        private int _id;
        private int _userId;
        private string _token;

        public int Id { get { return _id; } set { _id = value; } }
        public int UserId { get { return _userId; } set { _userId = value; } }
        public string Token { get { return _token; } set { _token = value; } }

    }
}
