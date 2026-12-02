using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollectorsApp.Model
{
    public class Login
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [MaxLength(32)]
        public string Username { get; set; }
        [MaxLength(254)]
        public string EmailAddress { get; set; }
        [MaxLength(16)]
        public string Password { get; set; }
        public string ProfilePicURL { get; set; }
        public List<Collection> Collections { get; set; }
    }
}
