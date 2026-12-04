using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace DatingApp.ViewModels.Interfaces
{
    // Interface UI -> Backend && Backend -> Interface UI
    internal static class MainPage
    {
        public static void Init()
        {
            Debug.WriteLine("MainPageInit");
            Models.Manager.Init();
        }
    }
}
