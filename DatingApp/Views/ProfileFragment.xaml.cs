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
using System.Collections.ObjectModel;

using Interface = DatingApp.ViewModels.Interfaces.ProfileFragment;


namespace DatingApp.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    /// Wenn Schalter von sportlichkeit des partners egal aus ist, soll der slider dsrunter ausgegraut werden
    public sealed partial class ProfileFragment : FragmentPage
    {
        public ProfileFragment()
        {
            InitializeComponent();
            Interface.Init();

            // Testdaten, später löschen
            SetInterests(new List<string> { "Computers", "IT", "Robotics" });
            SetAvailableInterests(new List<string> { "Art", "History", "Cars", "Robotics" });
            SetHobbies(new List<string> { "Programming", "Chess" });
            SetAvailableHobbies(new List<string> { "Running", "Swimming", "Yoga", "Reading" });
            SetMusic(new List<string> { "Metal", "Rock" });
            SetAvailableMusic(new List<string> { "Pop", "Jazz", "Techno", "Electronic" });
        }

        // ---------- Interessen ----------
        ObservableCollection<string> interests = new();

        public void SetInterests(IEnumerable<string> list)
        {
            interests = new ObservableCollection<string>(list);
            InterestsList.ItemsSource = interests;
        }

        public void AddInterest(string name)
        {
            if (!interests.Contains(name))
                interests.Add(name);
        }

        public void SetAvailableInterests(IEnumerable<string> list)
        {
            AvailableInterestsList.ItemsSource = list.ToList();
        }

        private void AvailableInterestsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AvailableInterestsList.SelectedItem is string name)
            {
                AddInterest(name);
                AvailableInterestsList.SelectedItem = null;
                AddInterestButton.Flyout.Hide();
            }
        }

        // ---------- Hobbys ----------
        ObservableCollection<string> hobbies = new();

        public void SetHobbies(IEnumerable<string> list)
        {
            hobbies = new ObservableCollection<string>(list);
            HobbiesList.ItemsSource = hobbies;
        }

        public void AddHobby(string name)
        {
            if (!hobbies.Contains(name))
                hobbies.Add(name);
        }

        public void SetAvailableHobbies(IEnumerable<string> list)
        {
            AvailableHobbiesList.ItemsSource = list.ToList();
        }

        private void AvailableHobbiesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AvailableHobbiesList.SelectedItem is string name)
            {
                AddHobby(name);
                AvailableHobbiesList.SelectedItem = null;
                AddHobbyButton.Flyout.Hide();
            }
        }

        // ---------- Musik ----------
        ObservableCollection<string> music = new();

        public void SetMusic(IEnumerable<string> list)
        {
            music = new ObservableCollection<string>(list);
            MusicList.ItemsSource = music;
        }

        public void AddMusic(string name)
        {
            if (!music.Contains(name))
                music.Add(name);
        }

        public void SetAvailableMusic(IEnumerable<string> list)
        {
            AvailableMusicList.ItemsSource = list.ToList();
        }

        private void AvailableMusicList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AvailableMusicList.SelectedItem is string name)
            {
                AddMusic(name);
                AvailableMusicList.SelectedItem = null;
                AddMusicButton.Flyout.Hide();
            }
        }
    }
}