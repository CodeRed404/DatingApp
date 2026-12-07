using DatingApp.Views;
using Microsoft.UI.Xaml.Controls;
using System.Diagnostics;
using UiEvents = DatingApp.Views.UiGlobals.Events;

using Interface = DatingApp.ViewModels.Interfaces.MainPage;
using Microsoft.UI.Xaml;


namespace DatingApp
{
    public sealed partial class MainPage : Page
    {
        private static bool showLoginScreen = true;

        public MainPage()
        {
            InitializeComponent();
            Interface.Init();

            // Set event handlers
            Interface.SetShowLoginHandler((obj, e) => ShowLogin());
            Interface.SetShowHomeNormalHandler((obj, e) => ShowHomeNormal());

            // NavigateBarTo(typeof(HomeFragment));
            // NavBarDisableAllBut(typeof(ProfileFragment));
            //ShowLogin();
            Interface.ShowLogin();
        }


        private void ShowLogin()
        {
            // We want to show loginFragment instead of ProfileFragment
            GetNavBarItem(typeof(ProfileFragment))?.Visibility = Visibility.Collapsed;
            NavBarDisableAll();

            var loginFrag = GetNavBarItem(typeof(LoginFragment));
            loginFrag?.Visibility = Visibility.Visible;
            loginFrag?.IsEnabled = true;

            NavigateBarTo(typeof(LoginFragment));
        }

        // Disable login fragment and show normal ui & switch to HomeFragment
        private void ShowHomeNormal()
        {
            NavBarEnableAll();

            GetNavBarItem(typeof(LoginFragment))?.Visibility = Visibility.Collapsed;
            GetNavBarItem(typeof(ProfileFragment))?.Visibility = Visibility.Visible;

            NavigateBarTo(typeof(HomeFragment));
        }

        private NavigationViewItem? GetNavBarItem(Type tag)
        {
            // I don't care about bad code design anymore...
            // I'VE SEEN WAY WORSE IN THIS CODEBASE!!
            foreach (NavigationViewItem item in MainNavBar.MenuItems)
            {
                if ((item.Tag as string) == tag.ToString())
                    return item;
            }

            foreach (NavigationViewItem item in MainNavBar.FooterMenuItems)
            {
                if ((item.Tag as string) == tag.ToString())
                    return item;
            }

            return null;
        }


        private void NavBarDisableAll()
        {
            foreach (NavigationViewItem item in MainNavBar.MenuItems)
                    item.IsEnabled = false;

            foreach (NavigationViewItem item in MainNavBar.FooterMenuItems)
                    item.IsEnabled = false;
        }

        private void NavBarEnableAll()
        {
            foreach (NavigationViewItem item in MainNavBar.MenuItems)
                item.IsEnabled = true;

            foreach (NavigationViewItem item in MainNavBar.FooterMenuItems)
                item.IsEnabled = true;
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
            switch (uiEvent)
            {
                case UiEvents.FINISH:
                    // Not used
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

                case UiEvents.LOGIN_MV_REGISTER:
                    //GetNavBarItem(typeo)
                    break;
            }
        }
    }
}
