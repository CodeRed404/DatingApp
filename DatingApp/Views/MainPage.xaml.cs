using DatingApp.Views;
using Microsoft.UI.Xaml.Controls;
using System.Diagnostics;
using UiEvents = DatingApp.Views.UiGlobals.Events;

using Interface = DatingApp.ViewModels.Interfaces.MainPage;
using Microsoft.UI.Xaml;
using ABI.System.Collections;

namespace DatingApp
{
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
            Interface.Init();

            if (Application.Current is App app)

            NavigateToPage(typeof(HomeFragment));
        }

        private void NavBar_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs e)
        {
            if (e.InvokedItemContainer != null && e.InvokedItemContainer.Tag != null) {
                Type navPageType = Type.GetType(e.InvokedItemContainer.Tag.ToString());
                NavigateToPage(navPageType);
            } else {
                Debug.WriteLine("MainPage.xaml.cs: NavBar_ItemInvoked failed. InvokedItemContainer or Tag is invalid!");
            }
        }

        //private object Get

        // Whole string like "DatingApp.Views.HomeFragment"
        private void NavigateToPage(/*string page*/ Type navPageType)
        {
            /*foreach (NavigationViewItem item in MainNavBar.MenuItems) {
                if (item.Tag.ToString() == page) {
                }
            }*/

            Type prevNavPage = MainFrame.CurrentSourcePageType;

            if (navPageType != null && navPageType != prevNavPage) {
                MainFrame.Navigate(navPageType);

                // Set event handling callback
                if (MainFrame.Content is FragmentPage page) {
                    page.SetEventHandler(EventReceiver);
                }

            } else {
                Debug.WriteLine("MainPage.xaml.cs: NavigateToPage failed. Alredy on same page or page == null");
            }
        }

        public void ToggleNavView()
        {
            MainNavBar.IsPaneOpen = !MainNavBar.IsPaneOpen;
        }

        public void EventReceiver(object? obj, UiEvents uiEvent)
        {
            Debug.WriteLine("MainPage.xaml.cs: Event received: " + uiEvent);
            switch (uiEvent)
            {
                //
                case UiEvents.FINISH:
                    
                    break;

                case UiEvents.EXIT:
                    if (Application.Current is App app)
                        app.Window?.Close();
                    break;

                case UiEvents.MV_HOME:
                    NavigateToPage(typeof(HomeFragment));
                    break;

                case UiEvents.MV_MESSAGES:
                    NavigateToPage(typeof(MessagesFragment));
                    break;

                case UiEvents.MV_DATES:
                    NavigateToPage(typeof(DatesFragment));
                    break;

                case UiEvents.MV_PROFILE:
                    NavigateToPage(typeof(ProfileFragment));
                    break;

                case UiEvents.MV_SETTINGS:
                    NavigateToPage(typeof(SettingsFragment));
                    break;
            }
        }
    }
}
