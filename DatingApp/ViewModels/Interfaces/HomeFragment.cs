using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace DatingApp.ViewModels.Interfaces
{
    internal static class HomeFragment
    {
        public class ProfileEventArgs : EventArgs
        {
            public string shortInfo { get; }
            public string distance { get; }
            public string info { get; }


            public ProfileEventArgs(string shortInfo, string distance, string info)
            {
                this.shortInfo = shortInfo;
                this.distance = distance;
                this.info = info;
            }
        }

        private static event EventHandler<ProfileEventArgs>? m_showProfileEventHandler;


        // For internal use only!
        public static void SetShowProfileEventHandler(EventHandler<ProfileEventArgs>? handler)
        {
            m_showProfileEventHandler = handler;
        }


        public static void Init()
        {
            Debug.WriteLine("HomeFragment");
            UpdatePartner();
        }

        public static void ShowProfile(Models.Manager.ProfileInfo pInfo)
        {
            m_showProfileEventHandler?.Invoke(null, new ProfileEventArgs(pInfo.shortInfo, pInfo.distance, pInfo.info));
        }

        // X button on the left
        public static void ButtonDeclineClick()
        {
            Models.Manager.NextSuggestionProfile();
            UpdatePartner();
        }

        // Hearth button in the middle
        public static void ButtonDateClick()
        {
            Models.Manager.LikeCurrentSuggestionProfil();
            UpdatePartner();
        }

        // Back button on the right
        public static void ButtonBackClick()
        {
            Models.Manager.LastSeggestionProfil();
            UpdatePartner();
        }

        private static void UpdatePartner()
        {
            ShowProfile(Models.Manager.m_currentSuggestedProfilInfo);
        }
    }
}
