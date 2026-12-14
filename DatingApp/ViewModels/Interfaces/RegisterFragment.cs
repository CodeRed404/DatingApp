using System;
using System.Collections.Generic;
using System.Text;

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

        public static void ButtonRegisterClick(string username, string firstName, string lastName, string age,
            string streetAndHouseNumber, string postalCode, string city, string password)
        {
            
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
