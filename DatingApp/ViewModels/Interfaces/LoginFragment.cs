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
        public static void Login(string username, string password) // change return type to void
        {
            Models.Profiles.Profil? profil = Services.Sqlite.LoadProfile(username);

            if (profil == null)
            {
                DieseFunktionIstDafuerDaUmDenUserDenFehlerAnzeigenUndSieIstNurDaBisKussKussDieEchteFunktionMachtAlsoNurTemoraer("user not found, maybe mistyped or register a new account. (usernames are only in small characters!)");
            }

            if (Models.Auth.Password.Verify(password, profil.m_password.m_password_salt_hash))
            {

            }
        }

        private static void DieseFunktionIstDafuerDaUmDenUserDenFehlerAnzeigenUndSieIstNurDaBisKussKussDieEchteFunktionMachtAlsoNurTemoraer(string error)
        {
            // (Vermutlich:?) Content vom Textbox auf error aendern
        }
    }
}
