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

using Interface = DatingApp.ViewModels.Interfaces.MessagesFragment;

namespace DatingApp.Views
{
    public sealed partial class MessagesFragment : FragmentPage
    {
        public MessagesFragment()
        {
            InitializeComponent();
            Interface.Init();

            InitializeComponent();
            Interface.Init();
            TestDaten.Starten(this);
        }

        private void ButtonSendClick(object sender, RoutedEventArgs e)
        {
            //Interface.SendMessage(MessageTextBox.Text);
        }
    }

    public class TestChat
    {
        public string Name { get; set; }
        public ObservableCollection<TestNachricht> Nachrichten { get; } = new();
    }

    public class TestNachricht
    {
        public string Text { get; set; }
    }

    public static class TestDaten
    {
        static ObservableCollection<TestChat> chats = new();

        public static void ChatHinzufuegen(string name)
        {
            chats.Add(new TestChat { Name = name });
        }

        public static void NachrichtHinzufuegen(string chatName, string text)
        {
            foreach (var chat in chats)
            {
                if (chat.Name == chatName)
                    chat.Nachrichten.Add(new TestNachricht { Text = text });
            }
        }

        public static void Starten(MessagesFragment seite)
        {
            seite.ChatListe.ItemsSource = chats;

            seite.ChatListe.SelectionChanged += (s, e) =>
            {
                if (seite.ChatListe.SelectedItem is TestChat chat)
                {
                    seite.ChatPartnerName.Text = chat.Name;
                    seite.NachrichtenListe.ItemsSource = chat.Nachrichten;
                }
            };

            // ---- TESTBEFEHLE: hier beliebig ergänzen ----
            ChatHinzufuegen("Merle");
            ChatHinzufuegen("Anna");
            NachrichtHinzufuegen("Merle", "Hey! Wie gehts?");
            NachrichtHinzufuegen("Merle", "Alles gut bei dir?");
            NachrichtHinzufuegen("Anna", "Hallo!");
        }
    }
}
