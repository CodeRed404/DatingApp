using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

using Interface = DatingApp.ViewModels.Interfaces.HomeFragment;

namespace DatingApp.Views
{
    public sealed partial class HomeFragment : FragmentPage
    {
        public HomeFragment()
        {
            InitializeComponent();
            Interface.Init();
        }

        private void ButtonDeclineClick(object sender, RoutedEventArgs e)
        {
            Interface.ButtonDeclineClick();
        }

        private void ButtonDateClick(object sender, RoutedEventArgs e)
        {
            Interface.ButtonDateClick();
        }

        private void ButtonBackClick(object sender, RoutedEventArgs e)
        {
            Interface.ButtonBackClick();
        }
    }
}
