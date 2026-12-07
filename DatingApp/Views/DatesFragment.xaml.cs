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
            Interface.Init();
        }

        private void ButtonExploreClick(object sender, RoutedEventArgs e)
        {
            SendEvent(UiGlobals.Events.MV_HOME);
        }
    }
}
