using DatingApp.Models.Profiles;
using DatingApp.Services;
using System;
using System.Collections.Generic;
using System.Text;
using Windows.Media.Core;
using Windows.Media.Playback;

namespace DatingApp.ViewModels.Interfaces
{
    class RegisterFragment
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

        }

        public static async void ButtonRegisterClick(string username, bool male, string firstName, string lastName, string age,
            string street, string houseNumber, string postalCode, string city, string password)
        {
            HideErrorMessage();

            if (username == string.Empty || firstName == string.Empty || lastName == string.Empty || age == string.Empty || street == string.Empty || houseNumber == string.Empty || postalCode == string.Empty || city == string.Empty || password == string.Empty)
            {
                ShowErrorMessage("Bitte füllen Sie alles aus.");
                return;
            }

            const string alphabet = "abcdefghijklmnopqrstuvwxyz";
            string legalCharactersName = alphabet + alphabet.ToUpper() + "0123456789" + "_";
            string usernameErrorCharacters = string.Empty;
            bool usernameError = false;
            for (int i = 0; i < username.Length; i++)
            {
                char c = username[i];
                if (!legalCharactersName.Contains(c))
                {
                    usernameErrorCharacters += $"Zeichen {i + 1}: " + c;
                    usernameError = true;

                    if (i < username.Length)
                        usernameErrorCharacters += "; ";
                }
            }
            if (usernameError)
            {
                ShowErrorMessage($"In Ihrem Benutzername dürfen ausschließlich a-z, A-Z, 0-9 und _ verwendet werden. (Fehler: {usernameErrorCharacters})");
                return;
            }

            if (username != username.ToLower())
            {
                ShowErrorMessage("Username muss kleingeschreiben sein.");
                return;
            }

            var maxCharacters_firstname = Sqlite.GetDataMaxLenght(Sqlite.DATA.FIRST_NAME);
            var maxCharacters_lastname = Sqlite.GetDataMaxLenght(Sqlite.DATA.LAST_NAME);
            if (firstName.Length > maxCharacters_firstname)
            {
                ShowErrorMessage("Ihr Vorname darf nicht länger als " + Convert.ToString(maxCharacters_firstname) + " Zeichen lang.");
                return;
            }
            else if (lastName.Length > maxCharacters_lastname)
            {
                ShowErrorMessage("Ihr Nachname darf nicht länger als " + Convert.ToString(maxCharacters_lastname) + " Zeichen lang.");
                return;
            }

            uint converted_age;
            try
            {
                converted_age = Convert.ToUInt32(age);

                if (converted_age < 18)
                {
                    ShowErrorMessage("Sie müssen mindestens 18 Jahre alt sein, um sich Registrieren können.");
                    return;
                }
            }
            catch
            {
                ShowErrorMessage("Dein Alter enthält einen Fehler, wenn Sie es nicht beheben können, kontaktieren Sie unser Support-Team");
                return;
            }

            Models.Auth.Password userPassword = new Models.Auth.Password(password);
            
            if (userPassword == null)
            {
                ShowErrorMessage("Es gab ein unerwartetes Problem mit Ihrem Passwort, bitte überprüfen Sie Ihr Password und starten Sie fixie ggf. neu. Wenn nichts hilft, kontaktieren Sie unser Support-Team.");
                return;
            }

            Profile.Address address = new Profile.Address();
            address.postalCode = postalCode;
            address.city = city;
            address.street = street;
            address.houseNumber = houseNumber;

            Models.Profiles.Profile profile = new Models.Profiles.Profile(username, male, firstName, lastName, converted_age, address, userPassword);

            await profile.SetAddressAsync(profile.m_address);

            if (profile == null)
            {
                ShowErrorMessage("Es gab einen unerwarteten Fehler bei der der Erstellung Ihres Profils, bitte versuchen Sie es erneut und kontaktieren Sie ggf. unser Support-Team");
                return;
            }

            Sqlite.SaveProfile(profile);
            MediaPlayer player = new MediaPlayer();
            player.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///Assets/Sounds/login.wav"));
            player.Play();

            MainPage.ShowLogin();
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
