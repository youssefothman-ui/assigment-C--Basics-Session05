using System;
using System.Collections.Generic;
using System.Text;

namespace assigment_C__Basics_Session05
{
    internal class Book
    {
        // Q1: Add a private string password = "secret"; field to a Book class.
        private string password = "secret";

        //Q2: Add an internal int copiesInStock = 5; field to Book.
        internal int copiesInStock = 5;

        // Q3: Add a public string Title; field to Book.
        public string Title = "Clean Code";

        // Q4: Declare an enum Genre { Fiction, NonFiction, Science }.
        public enum Genre
        {
            Fiction,
            NonFiction,
            Science
        }

        public Genre BookGenre { get; set; }



    }
}
