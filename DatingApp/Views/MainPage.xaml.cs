using DatingApp.Views;
using Microsoft.UI.Xaml.Controls;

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
    }
}
