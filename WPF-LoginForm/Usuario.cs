using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF_LoginForm
{
    public class Usuario
    {
        public string User;
        public string Contra;

        public Usuario(string user, string contra)
        {
            User = user;
            Contra = contra;
        }
    }
}
