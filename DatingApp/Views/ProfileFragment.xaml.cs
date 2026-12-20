using DatingApp.Models.Profiles;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Interface = DatingApp.ViewModels.Interfaces.ProfileFragment;


namespace DatingApp.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    /// Wenn Schalter von sportlichkeit des partners egal aus ist, soll der slider dsrunter ausgegraut werden
    public sealed partial class ProfileFragment : FragmentPage
    {

        // Thanks claude, I'm not doing this translation shit manually!! ~Markus
        private readonly List<string> INTERESTS_TRANSLATION = new()
        {
            "Kunst",              // ART
            "Geschichte",         // HISTORY
            "Mathematik",         // MATHEMATICS
            "Computer",           // COMPUTERS
            "IT",                 // IT
            "Robotik",            // ROBOTICS
            "Street-Art",         // STREET_ART
            "Videoproduktion",    // VIDEO_PRODUCTION
            "Astronomie",         // ASTRONOMY
            "Medizin",            // MEDICINE
            "Fotografie",         // PHOTOGRAPHY
            "Psychologie",        // PSYCHOLOGY
            "Spiritualität",      // SPIRITUALITIY
            "Wissenschaft",       // SCIENCE
            "Tiere",              // ANIMALS
            "Mode",               // FASHION
            "Grafikdesign",       // GRAPHIC_DESIGN
            "Algorithmen",        // ALGORITHMS
            "Cybersicherheit",    // CYBER_SECURITY
            "Autos",              // CARS
            "Kultur"              // CULTURE
        };

        private readonly List<string> HOBBY_TRANSLATION = new()
        {
            "Schach",             // CHESS
            "Meditation",         // MEDITATION
            "Brettspiele",        // BOARD_GAMES
            "Strategiespiele",    // STRATEGY_GAMES
            "Laufen",             // RUNNING
            "Schwimmen",          // SWIMMING
            "Surfen",             // SURFING
            "Yoga",               // YOGA
            "Tanzen",             // DANCING
            "Zeichnen",           // DRAWING
            "Fliegen",            // FLYING
            "Joggen",             // JOGGING
            "Lesen",              // READING
            "Skateboarden",       // SCATEBOARDING
            "Reisen",             // TRAVELING
            "Tennis",             // TENNIS
            "Ringen",             // WRESTLING
            "Volleyball",         // VOLLEYBALL
            "Eishockey",          // ICE_HOCKEY
            "Fußball",            // FOOTBALL
            "Bowling",            // BOWLING
            "Basketball",         // BASKETBALL
            "Baseball",           // BASEBALL
            "Badminton",          // BADMINTON
            "Angeln",             // FISHING
            "Klettern",           // CLIMBING
            "Camping",            // CAMPING
            "Programmieren",      // PROGRAMMING
            "Backen",             // BAKING
            "Puzzeln",            // PUZZLES
            "Modellbau",          // MODEL_BUILDING
            "3D-Druck"            // PRINTING_3D
        };

        private readonly List<string> MUSIC_GENRE_TRANSLATION = new()
        {
            "Pop",                // POP
            "Hip-Hop",            // HIP_HOP
            "Rock",               // ROCK
            "Elektronische Musik",// ELECTRONIC
            "Country",            // COUNTRY
            "Indie",              // INDIE
            "Metal",              // METAL
            "Jazz",               // JAZZ
            "Funk",               // FUNK
            "Soul",               // SOUL
            "Klassik",            // CLASSICAL
            "Folk",               // FOLK
            "Punk",               // PUNK
            "Alternative",        // ALTERNATIVE
            "House",              // HOUSE
            "Techno",             // TECHNO
            "Disco",              // DISCO
            "Psychedelic",        // PSYCHEDELIC
            "Trap",               // TRAP
            "Hardrock",           // HARD_ROCK
            "New Wave",           // NEW_WAVE
            "Death Metal",        // DEATH_METAL
            "Speed Metal",        // SPEED_METAL
            "Dark Wave",          // DARK_WAVE
            "Noise",              // NOISE
            "Southern Rock"       // SOUTHERN_ROCK
        };

        private readonly List<string> COLOR_TRANSLATION = new()
        {
            "Rot",                // RED
            "Grün",               // GREEN
            "Blau",               // BLUE
            "Orange",             // ORANGE
            "Gelb",               // YELLOW
            "Rosa",               // PINK
            "Lila",               // PURPLE
            "Braun",              // BROWN
            "Grau",               // GRAY
            "Weiß",               // WHITE
            "Schwarz"             // BLACK
        };

        private Profile? m_currProfile;

        // Holds current values to display
        private ObservableCollection<string> m_currInterests = new();
        private ObservableCollection<string> m_currHobbys = new();
        private ObservableCollection<string> m_currMusicTaste = new();


        public ProfileFragment()
        {
            InitializeComponent();

            Interface.SetShowProfileEventHandler((obj, e) => ShowProfile(e));
            Interface.Init();
        }


        private void ShowProfile(Profile profile)
        {
            m_currProfile = profile;

            shortInfoTextBlock.Text = profile.m_firstname + ", " + profile.m_age;
            usernameTextBlock.Text = profile.m_username;

            cityTextBlock.Text = profile.m_address.city;

            // Set interests
            foreach (Profile.INTEREST interest in profile.m_interests)
                m_currInterests.Add(INTERESTS_TRANSLATION.ElementAt((int)interest));

            // Set Hobbys
            foreach (Profile.HOBBY hobby in profile.m_hobbies)
                m_currHobbys.Add(HOBBY_TRANSLATION.ElementAt((int)hobby));

            // Set Music tastes
            foreach (Profile.MUSIC_GENRE genre in profile.m_musicTaste)
                m_currMusicTaste.Add(MUSIC_GENRE_TRANSLATION.ElementAt((int)genre));

            // aboutTextBlock.Text = profile. // Not implemented yet

            petSwitch.IsOn = profile.m_hasPets;
            smokingSwitch.IsOn = profile.m_isSmoker;
            humorSlider.Value = profile.m_humor;
            sportySlider.Value = profile.m_sporty;

            smokingAnnoyanceSlider.Value = profile.m_smokingHate;
            petAnnoyanceSlider.Value = profile.m_petsHate;
            sportyNoMattersSwitch.IsOn = profile.m_partner_sporty_not_matters;
            sportyWishSlider.Value = profile.m_partner_sporty_wish;
        }

        private void SaveProfileButtonCLick(object sender, RoutedEventArgs e)
        {
            if (m_currProfile == null)
                return;


            m_currProfile.m_interests.Clear();
            foreach (string interest in m_currInterests) {
                int i = INTERESTS_TRANSLATION.IndexOf(interest);
                if (i < 0) continue;

                m_currProfile.m_interests.Add((Profile.INTEREST)i);
            }

            m_currProfile.m_hobbies.Clear();
            foreach (string hobby in m_currHobbys)
            {
                int i = HOBBY_TRANSLATION.IndexOf(hobby);
                if (i < 0) continue;

                m_currProfile.m_hobbies.Add((Profile.HOBBY)i);
            }

            m_currProfile.m_musicTaste.Clear();
            foreach (string genre in m_currMusicTaste)
            {
                int i = MUSIC_GENRE_TRANSLATION.IndexOf(genre);
                if (i < 0) continue;

                m_currProfile.m_musicTaste.Add((Profile.MUSIC_GENRE)i);
            }


            m_currProfile.m_hasPets = petSwitch.IsOn;
            m_currProfile.m_isSmoker = smokingSwitch.IsOn;
            m_currProfile.m_humor = (float)humorSlider.Value;
            m_currProfile.m_sporty = (float)sportySlider.Value;

            m_currProfile.m_smokingHate = (float)smokingAnnoyanceSlider.Value;
            m_currProfile.m_petsHate = (float)petAnnoyanceSlider.Value;
            m_currProfile.m_partner_sporty_not_matters = sportyNoMattersSwitch.IsOn;
            m_currProfile.m_partner_sporty_wish = (float)sportyWishSlider.Value;

            Interface.SaveProfileButtonClick(m_currProfile);
        }


        private void AvailableInterestsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AvailableInterestsList.SelectedItem is string interest)
                if (!m_currInterests.Contains(interest))
                    m_currInterests.Add(interest);
        }

        private void AvailableHobbiesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AvailableHobbiesList.SelectedItem is string hobby)
                if (!m_currHobbys.Contains(hobby))
                    m_currHobbys.Add(hobby);
        }

        private void AvailableMusicList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AvailableMusicList.SelectedItem is string genre)
                if (!m_currMusicTaste.Contains(genre))
                    m_currMusicTaste.Add(genre);
        }
    }
}