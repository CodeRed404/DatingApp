using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace DatingApp.Models.Profiles
{
    internal class PublicProfile
    {
        internal readonly string m_firstname;
        internal readonly string m_lastname;

        internal PublicProfile(string firstname, string lastname)
        {
            m_firstname = firstname;
            m_lastname = lastname;
        }
    }
}
