using System;
using System.Collections.Generic;
using System.Text;

namespace DatingApp.Models.Profiles
{
    internal class User
    {
        internal string FirstName { get; set; } = string.Empty;
        internal string LastName { get; set; } = string.Empty;
        internal int Age { get; set; } = default;

        internal List<string> Hobbies { get; set; } = new();
    }
}
