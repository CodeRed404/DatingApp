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

using Interface = DatingApp.ViewModels.Interfaces.DatesFragment;

namespace DatingApp.Views
{
    public sealed partial class DatesFragment : FragmentPage
    {
        public DatesFragment()
        {
            InitializeComponent();
            Interface.SetMatch1EventHandler((obj, str) => SetMatch1(str));
            Interface.SetMatch2EventHandler((obj, str) => SetMatch2(str));
            Interface.SetMatch3EventHandler((obj, str) => SetMatch3(str));
            Interface.Init();
        }

        private void ButtonExploreClick(object sender, RoutedEventArgs e)
        {
            SendEvent(UiGlobals.Events.MV_HOME);
        }

        private void SetMatch1(string? nameAgeText)
        {
            if (nameAgeText == null) {
                LayoutFirst.Visibility = Visibility.Collapsed;
            } else {
                NameAgeTextblockFirst.Text = nameAgeText;
                LayoutFirst.Visibility = Visibility.Visible;
            }

            CheckNoMatches();
        }

        private void SetMatch2(string? nameAgeText)
        {
            if (nameAgeText == null)
            {
                LayoutSecond.Visibility = Visibility.Collapsed;
            }
            else
            {
                NameAgeTextblockSecond.Text = nameAgeText;
                LayoutSecond.Visibility = Visibility.Visible;
            }

            CheckNoMatches();
        }

        private void SetMatch3(string? nameAgeText)
        {
            if (nameAgeText == null)
            {
                LayoutThird.Visibility = Visibility.Collapsed;
            }
            else
            {
                NameAgeTextblockThird.Text = nameAgeText;
                LayoutThird.Visibility = Visibility.Visible;
            }

            CheckNoMatches();
        }

        private void CheckNoMatches()
        {
            bool l1 = LayoutFirst.Visibility == Visibility.Collapsed;
            bool l2 = LayoutSecond.Visibility == Visibility.Collapsed;
            bool l3 = LayoutThird.Visibility == Visibility.Collapsed;

            if (l1 && l2 && l3)
                NoMatchesTextBlock.Visibility = Visibility.Visible;
            else
                NoMatchesTextBlock.Visibility = Visibility.Collapsed;
        }
    }
}
