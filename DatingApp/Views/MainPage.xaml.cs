using DatingApp.Views;
using Microsoft.UI.Xaml.Controls;
using System.Diagnostics;

using Interface = DatingApp.ViewModels.Interfaces.MainPage;

namespace DatingApp
{
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
            Interface.Init();

            MainFrame.Navigate(typeof(HomeFragment));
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

        private void NavigateToPage(Type navPageType)
        {
            Type prevNavPage = MainFrame.CurrentSourcePageType;

            if (navPageType != null && navPageType != prevNavPage) {
                MainFrame.Navigate(navPageType);
            } else {
                Debug.WriteLine("MainPage.xaml.cs: NavigateToPage failed. Alredy on same page or page == null");
            }
        }


        public void asasd()
        {


        }
    }
}
