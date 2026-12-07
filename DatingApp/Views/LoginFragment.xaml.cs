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

using Interface = DatingApp.ViewModels.Interfaces.LoginFragment;

namespace DatingApp.Views;


public sealed partial class LoginFragment : FragmentPage
{
    public LoginFragment()
    {
        InitializeComponent();
        Interface.Init();

        Interface.SetShowErrMsgHandler((obj, message) => ShowErrorMessage(message));
        Interface.SetHideErrMsgHandler((obj, e) => HideErrorMessage());
    }

    private void ButtonLoginClick(object sender, RoutedEventArgs e)
    {
        Interface.Login(UsernameBox.Text, PasswordBox.Password);
    }

    private void ButtonRegister(object sender, RoutedEventArgs e)
    {
        //DatingApp.ViewModels.Interfaces.MainPage.ShowHomeNoLogin();
    }

    private void ShowErrorMessage(string errMessage)
    {
        ErrorTextBlock.Text = errMessage;
        ErrorTextBlock.Visibility = Visibility.Visible;
    }

    private void HideErrorMessage()
    {
        ErrorTextBlock.Visibility = Visibility.Collapsed;        
    }
}
