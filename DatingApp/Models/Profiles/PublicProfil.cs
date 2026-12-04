using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace DatingApp.Models.Profiles
{
    internal class PublicProfil
    {
        internal readonly string m_firstname;
        internal readonly string m_lastname;

        internal PublicProfil(string firstname, string lastname)
        {
            m_firstname = firstname;
            m_lastname = lastname;
        }
    }
}
