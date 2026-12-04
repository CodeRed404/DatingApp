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


            //NavigateBarTo(typeof(HomeFragment));
            NavigateToPage(typeof(LoginPage));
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

        private void NavigateBarTo(Type page)
        {
            // I really hate this
            foreach (NavigationViewItem item in MainNavBar.MenuItems)
            {
                if (Type.GetType(item.Tag.ToString()) == page)
                {
                    MainNavBar.SelectedItem = item;
                    NavigateToPage(page);
                }
            }

            foreach (NavigationViewItem item in MainNavBar.FooterMenuItems)
            {
                if (Type.GetType(item.Tag.ToString()) == page)
                {
                    MainNavBar.SelectedItem = item;
                    NavigateToPage(page);
                }
            }
        }

        // Whole string like "DatingApp.Views.HomeFragment"
        private void NavigateToPage(Type navPageType)
        {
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
                    NavigateBarTo(typeof(HomeFragment));
                    break;

                case UiEvents.MV_MESSAGES:
                    NavigateBarTo(typeof(MessagesFragment));
                    break;

                case UiEvents.MV_DATES:
                    NavigateBarTo(typeof(DatesFragment));
                    break;

                case UiEvents.MV_PROFILE:
                    NavigateBarTo(typeof(ProfileFragment));
                    break;

                case UiEvents.MV_SETTINGS:
                    NavigateBarTo(typeof(SettingsFragment));
                    break;
            }
        }
    }
}
