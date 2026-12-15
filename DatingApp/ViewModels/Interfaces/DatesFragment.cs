using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Windows.Devices.Bluetooth.Advertisement;

namespace DatingApp.ViewModels.Interfaces
{
    internal static class DatesFragment
    {
        private static event EventHandler<string?>? m_setMatch1EventHandler;
        private static event EventHandler<string?>? m_setMatch2EventHandler;
        private static event EventHandler<string?>? m_setMatch3EventHandler;


        // For internal use only!
        public static void SetMatch1EventHandler(EventHandler<string?> handler)
        {
            m_setMatch1EventHandler = handler;
        }

        // For internal use only!
        public static void SetMatch2EventHandler(EventHandler<string?> handler)
        {
            m_setMatch2EventHandler = handler;
        }

        // For internal use only!
        public static void SetMatch3EventHandler(EventHandler<string?> handler)
        {
            m_setMatch3EventHandler = handler;
        }

        public static void Init()
        {
            Debug.WriteLine("DatesFragment");
        }

        public static void SetMatch1(string? nameAgeText)
        {
            m_setMatch1EventHandler?.Invoke(null, nameAgeText);
        }

        public static void SetMatch2(string? nameAgeText)
        {
            m_setMatch2EventHandler?.Invoke(null, nameAgeText);
        }

        public static void SetMatch3(string? nameAgeText)
        {
            m_setMatch3EventHandler?.Invoke(null, nameAgeText);
        }
    }
}
