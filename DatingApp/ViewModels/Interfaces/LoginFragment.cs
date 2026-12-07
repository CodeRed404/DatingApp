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
        public static void Login(string username, string password)
        {
            if (username != username.ToLower())
            {
                DieseFunktionIstDafuerDaUmDenUserDenFehlerAnzeigenUndSieIstNurDaBisKussKussDieEchteFunktionMachtAlsoNurTemoraer("username need to be in low characters");
                return;
            }
            Models.Profiles.Profile? profil = Services.Sqlite.LoadProfile(username);

            if (profil == null)
            {
                DieseFunktionIstDafuerDaUmDenUserDenFehlerAnzeigenUndSieIstNurDaBisKussKussDieEchteFunktionMachtAlsoNurTemoraer("user not found, maybe mistyped or register a new account.");
                return;
            }

            if (Models.Auth.Password.Verify(password, profil.m_password.m_password_salt_hash))
            {
                if (Models.Manager.LoadProfil(username))
                {
                    ViewModels.Interfaces.MainPage.ShowHomeNoLogin();
                    return;
                }
                DieseFunktionIstDafuerDaUmDenUserDenFehlerAnzeigenUndSieIstNurDaBisKussKussDieEchteFunktionMachtAlsoNurTemoraer("Could not load profil, try closing and opening fixie.");
                return;
            }
            DieseFunktionIstDafuerDaUmDenUserDenFehlerAnzeigenUndSieIstNurDaBisKussKussDieEchteFunktionMachtAlsoNurTemoraer("Wrong password");
            return;
        }

        private static void DieseFunktionIstDafuerDaUmDenUserDenFehlerAnzeigenUndSieIstNurDaBisKussKussDieEchteFunktionMachtAlsoNurTemoraer(string error)
        {
            // (Vermutlich:?) Content vom Textbox auf error aendern
        }
    }
}
