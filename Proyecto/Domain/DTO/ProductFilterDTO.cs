using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO
{
    public class ProductFilterDTO
    {
        private int _userId;
        private string? _text;

        public string? Text { get { return _text; } set { _text = value; } }
        public int UserId { get { return _userId; } set { _userId = value; } }
    }
}

