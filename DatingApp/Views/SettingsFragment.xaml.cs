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

using Interface = DatingApp.ViewModels.Interfaces.SettingsFragment;

namespace DatingApp.Views
{
    public sealed partial class SettingsFragment : FragmentPage
    {
        public SettingsFragment()
        {
            InitializeComponent();

            Interface.SetShowSettingsEventHandler((obj, e) => ShowSettings(e));
            Interface.Init();
        }

        private void ShowSettings(Interface.Settings settings)
        {
            ProfileVisibleSwitch.IsOn = settings.profileVisible;
            OnlineStatusVisibleSwitch.IsOn = settings.onlineStatusVisible;
        }

        private void SaveChangesButtonClick(object sender, RoutedEventArgs e)
        {
            Interface.Settings set = new()
            {
                profileVisible = ProfileVisibleSwitch.IsOn,
                onlineStatusVisible = ProfileVisibleSwitch.IsOn
            };
            Interface.SaveChangesButtonClick(set);
        }
    }
}
