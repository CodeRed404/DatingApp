using System;
using System.Collections.Generic;
using System.Text;

namespace DatingApp.Models.Profiles
{
    internal class PublicProfil
    {
        internal Str m_username { get; private set; } = Str.Empty; // weg
        internal Str m_firstname { get; private set; } = Str.Empty;
        internal Str m_lastname { get; private set; } = Str.Empty;
        internal Str m_email { get; private set; } = Str.Empty;

        internal PublicProfil(Str username, Str firstname, Str lastname, Str email)
        {
            m_username = username;
            m_firstname = firstname;
            m_lastname = lastname;
            m_email = email;
        }
    }
}
