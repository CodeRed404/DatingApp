using DatingApp.Models.Profiles;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace DatingApp.ViewModels.Interfaces
{
    internal static class ProfileFragment
    {
        private static event EventHandler<Profile>? m_showProfileEventHandler;


        // For internal use only!!
        public static void SetShowProfileEventHandler(EventHandler<Profile> showProfileEventHandler)
        {
            m_showProfileEventHandler = showProfileEventHandler;
        }

        public static void Init()
        {
            Debug.WriteLine("ProfileFragment");
            if (Models.Manager.m_user != null)
                ShowProfile(Models.Manager.m_user);
        }


        // Call to display profile information
        public static void ShowProfile(Profile profile)
        {
            m_showProfileEventHandler?.Invoke(null, profile);
        }

        // Gets called when profile should be saved
        public static void SaveProfileButtonClick(Profile newProfile)
        {
            Models.Manager.m_user = newProfile;
            Models.Manager.SaveProfile();
        }
    }
}
