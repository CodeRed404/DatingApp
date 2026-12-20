using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace DatingApp.ViewModels.Interfaces
{
    // Interface UI -> Backend && Backend -> Interface UI
    internal static class MainPage
    {
        // MainPage needs to register events for this
        private static event EventHandler? m_showLoginHandler;
        private static event EventHandler? m_showHomeNormalHandler;


        // Only used by MainPage.xaml.cs
        public static void SetShowLoginHandler(EventHandler? showLoginHandler)
        {
            m_showLoginHandler = showLoginHandler;
        }

        // Only used by MainPage.xaml.cs
        public static void SetShowHomeNormalHandler(EventHandler? showHomeNormalHandler)
        {
            m_showHomeNormalHandler = showHomeNormalHandler;
        }

        public static void Init()
        {
            Debug.WriteLine("MainPageInit");
            //Models.Manager.Init();
        }

        // Call to show login screen
        public static void ShowLogin()
        {
            m_showLoginHandler?.Invoke(null, EventArgs.Empty);
        }

        // Call to hide login screen & open Home
        public static void ShowHomeNoLogin()
        {
            m_showHomeNormalHandler?.Invoke(null, EventArgs.Empty);
        }

    }
}
