using System;
using System.Collections.Generic;
using System.Text;

namespace DatingApp.Views
{
    public class UiGlobals
    {
        // Event Requests send back from fragments
        public enum Events
        {
            FINISH,
            EXIT,
            MV_HOME,
            MV_MESSAGES,
            MV_DATES,
            MV_PROFILE,
            MV_SETTINGS,
            MV_LOGIN,
            MV_REGISTER,
            MV_HOME_AL // Home after login / registration
        }
    }
}
