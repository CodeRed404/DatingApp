using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace DatingApp.Models.Profiles
{
    internal class PublicProfil
    {
        internal string m_username { get; private set; } = string.Empty; // weg
        internal string m_firstname { get; private set; } = string.Empty;
        internal string m_lastname { get; private set; } = string.Empty;
        internal string m_email { get; private set; } = string.Empty;

        internal PublicProfil(string username, string firstname, string lastname, string email)
        {
            m_username = username;
            m_firstname = firstname;
            m_lastname = lastname;
            m_email = email;
        }
    }
}
