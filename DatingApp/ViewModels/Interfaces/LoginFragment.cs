using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Windows.Media.Core;
using Windows.Media.Playback;

namespace DatingApp.ViewModels.Interfaces
{
    class LoginFragment
    {
        private static event EventHandler<string>? m_showErrMsgHandler;
        private static event EventHandler? m_hideErrMsgHandler;

        // For internal use only!
        public static void SetShowErrMsgHandler(EventHandler<string>? handler)
        {
            m_showErrMsgHandler = handler;
        }

        // For internal use only!
        public static void SetHideErrMsgHandler(EventHandler? handler)
        {
            m_hideErrMsgHandler = handler;
        }


        public static void Init()
        {
            Debug.WriteLine("LoginFragment");
        }

        // Called when "Anmelden" is pressed. Return true if login sucessfull, false otherwise
        public static async Task Login(string username, string password)
        {
            HideErrorMessage();

            if (username == string.Empty)
            {
                ShowErrorMessage("Type your username in.");
                return;
            }
            if (username != username.ToLower())
            {
                ShowErrorMessage("Username need to be in low characters.");
                return;
            }
            // Hmm, evenuell noch aendern (Also ans Ende packen (das Laden)), weil der ganze Profil erst geladen werden sollte wenn auch das Passwort richtig ist, für Sicherheit
            Models.Profiles.Profile? profil = Services.Sqlite.LoadProfile(username);

            if (profil == null)
            {
                ShowErrorMessage("User not found, maybe mistyped. Or register a new account.");
                return;
            }

            if (!Models.Auth.Password.Verify(password, profil.m_password.m_password_salt_hash))
            {
                if (password == string.Empty)
                {
                    ShowErrorMessage("Enter a password...");
                    return;
                }
                ShowErrorMessage("Wrong password...");
                return;
            }

            bool profilLoaded = await Models.Manager.LoadProfile(username);
            await Task.Delay(1100);
            if (profilLoaded)
            {
                /*
                if (!Models.Manager.LoadProfile(username))
                {
                    ShowErrorMessage("Es gab ein Problem beim laden Ihres Profils, bitte versuchen Sie es erneut und kontaktieren Sie ggf. unser Service-Team.");
                    return;
                }
                */
                ViewModels.Interfaces.MainPage.ShowHomeNoLogin();
                MediaPlayer player = new MediaPlayer();
                player.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///Assets/Sounds/login.wav"));
                player.Play();
                return;
            }

            ShowErrorMessage("Could not load profil, try closing and opening fixie.");
            return;
        }

        private static void ShowErrorMessage(string message)
        {
            m_showErrMsgHandler?.Invoke(null, message);
        }

        private static void HideErrorMessage()
        {
            m_hideErrMsgHandler?.Invoke(null, EventArgs.Empty);
        }
    }
}
