using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace DatingApp.ViewModels.Interfaces
{
    class LoginFragment
    {
        public static void Init()
        {
            Debug.WriteLine("LoginFragment");
        }

        // Called when "Anmelden" is pressed. Return true if login sucessfull, false otherwise
        public static bool Login(string username, string password)
        {

            return true;
        }
    }
}
