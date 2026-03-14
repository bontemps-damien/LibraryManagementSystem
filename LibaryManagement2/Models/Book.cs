using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LibaryManagement2.Models
{
    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public int PublicationYear { get; set; }
        public bool Available { get; set; }
    }
}