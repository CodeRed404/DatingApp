using DatingApp.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace DatingApp.ViewModels.Interfaces
{
    internal static class SettingsFragment
    {
        private static event EventHandler<Settings> m_showSettingsEventHandler;


        public struct Settings
        {
            internal bool profileVisible;
            internal bool onlineStatusVisible;


            // Fixie premium only! Implement in next sprint!
            internal int language;
            internal bool darkmode;
        }


        // For internal use only!!
        public static void SetShowSettingsEventHandler(EventHandler<Settings> showSettingsEventHandler)
        {
            m_showSettingsEventHandler = showSettingsEventHandler;
        }


        public static void Init()
        {
            Debug.WriteLine("SettingsFragment");
        }


        // Show settings to user (set all settings to defaults etc.)
        public static void ShowSettings(Settings settings)
        {
            m_showSettingsEventHandler.Invoke(null, settings);
        }

        // Gets called from settings fragment when saving changed settings
        public static void SaveChangesButtonClick(Settings newSettings)
        {

        }


        public static void DeleteProfile()
        {
            if (Models.Manager.m_user != null)
                Services.Sqlite.DeleteProfile(Models.Manager.m_user.m_username);

            Manager.Logout();
        }

        public static void Logout()
        {
            Manager.Logout();
        }
    }
}
