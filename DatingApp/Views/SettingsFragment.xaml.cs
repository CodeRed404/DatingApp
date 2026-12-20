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

        private async void ButtonChangePasswordClick(object sender, RoutedEventArgs e)
        {
            var oldBox = new PasswordBox { Header = "Altes Passwort" };
            var newBox = new PasswordBox { Header = "Neues Passwort" };
            var repeatBox = new PasswordBox { Header = "Neues Passwort wiederholen" };
            var errorText = new TextBlock
            {
                Foreground = new SolidColorBrush(Microsoft.UI.Colors.Red),
                Visibility = Visibility.Collapsed
            };

            var panel = new StackPanel { Spacing = 12, MinWidth = 320 };
            panel.Children.Add(oldBox);
            panel.Children.Add(newBox);
            panel.Children.Add(repeatBox);
            panel.Children.Add(errorText);

            var dialog = new ContentDialog
            {
                XamlRoot = ((FrameworkElement)sender).XamlRoot,
                Title = "Passwort ändern",
                PrimaryButtonText = "Speichern",
                CloseButtonText = "Abbrechen",
                DefaultButton = ContentDialogButton.Primary,
                Content = panel
            };

            dialog.PrimaryButtonClick += (s, args) =>
            {
                if (newBox.Password != repeatBox.Password)
                {
                    errorText.Text = "Die neuen Passwörter stimmen nicht überein.";
                    errorText.Visibility = Visibility.Visible;
                    args.Cancel = true;
                }
            };

            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                // Code der anderen: oldBox.Password, newBox.Password
            }
        }

        private async void ButtonDeleteAccountClick(object sender, RoutedEventArgs e)
        {
            var dialog = new ContentDialog
            {
                XamlRoot = ((FrameworkElement)sender).XamlRoot,
                Title = "Konto löschen",
                Content = new TextBlock
                {
                    Text = "Willst du dein Konto wirklich löschen? Das kann nicht rückgängig gemacht werden.",
                    TextWrapping = TextWrapping.Wrap
                },
                PrimaryButtonText = "Endgültig löschen",
                CloseButtonText = "Abbrechen",
                DefaultButton = ContentDialogButton.Close
            };

            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                Interface.DeleteProfile();
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Interface.Logout();
        }
    }
}