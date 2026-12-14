using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;


namespace DatingApp
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);

            AppWindow.SetIcon("/Assets/Fixie.ico");

            // Navigate the root frame to the main page on startup.
            RootFrame.Navigate(typeof(MainPage));

            Services.Sqlite.temp();
        }

        private void TitBar_PaneToggle(TitleBar tb, object obj)
        {
            if (RootFrame.Content is MainPage page)
                page.ToggleNavView();
        }
    }
}

public class TestChat
{
    public string Name { get; set; }
    public string LetzteNachricht { get; set; }
    public string Uhrzeit { get; set; }
}

public class TestNachricht
{
    public string Text { get; set; }
    public string Uhrzeit { get; set; }
    public bool IstMeine { get; set; }
}
