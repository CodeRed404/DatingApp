using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.UI.Xaml.Controls;
using UiEvents = DatingApp.Views.UiGlobals.Events;


namespace DatingApp.Views
{
    internal class FragmentPage : Page
    {
        private EventHandler<UiEvents> m_eventHandler;

        public void SetEventHandler(Func<object, UiEvents> handler)
        {
            //m_eventHandler += handler;
        }
        
        private void SendEvent(UiEvents uiEvent)
        {

            m_eventHandler?.Invoke(this, uiEvent);
        }

    }
}
