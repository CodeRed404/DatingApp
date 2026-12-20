using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;

using Interface = DatingApp.ViewModels.Interfaces.RegisterFragment;

namespace DatingApp.Views;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class RegisterFragment : FragmentPage
{
    public RegisterFragment()
    {
        InitializeComponent();
        Interface.SetShowErrMsgHandler((obj, message) => ShowErrorMessage(message));
        Interface.SetHideErrMsgHandler((obj, e) => HideErrorMessage());
        Interface.Init();
    }

    private void ButtonLoginClick(object sender, RoutedEventArgs e)
    {
        SendEvent(UiGlobals.Events.MV_LOGIN);
    }

    private void ButtonRegisterClick(object sender, RoutedEventArgs e)
    {
        Interface.ButtonRegisterClick(UsernameBox.Text, MaleToggle.IsOn, FirstnameBox.Text, LastNameBox.Text, AgeBox.Text,
            StreetBox.Text, LastNameBox.Text, PostalCodeBox.Text, CityBox.Text, PasswordBox.Password);
    }

    private void ShowErrorMessage(string errMessage)
    {
        ErrorText.Text = errMessage;
        ErrorText.Visibility = Visibility.Visible;
    }

    private void HideErrorMessage()
    {
        ErrorText.Visibility = Visibility.Collapsed;
    }
}
