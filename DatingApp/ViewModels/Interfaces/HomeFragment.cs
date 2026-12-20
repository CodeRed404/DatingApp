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
        }

        public static void ShowProfile(string shortInfo, string distance, string info)
        {
            m_showProfileEventHandler?.Invoke(null, new ProfileEventArgs(shortInfo, distance, info));
        }

        // X button on the left
        public static void ButtonDeclineClick()
        {
            
        }

        // Hearth button in the middle
        public static void ButtonDateClick()
        {

        }

        // Back button on the right
        public static void ButtonBackClick()
        {

        }
    }
}
