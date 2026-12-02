namespace assigment_C__Basics_Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            // Add a private string password = "secret"; field to a Book class.
            // Try to print it from Main (outside the class). What happens, and why?

            //Console.WriteLine(book.password);
            // Error: password is private and cannot be accessed outside Book.
            #endregion

            #region Q2
            // Add an internal int copiesInStock = 5; field to Book.
            // Print it from Main. Does it compile? Why?

            //Book book = new Book();

            //Console.WriteLine(book.copiesInStock);

            // Output: 5
            // It compiles because internal allows access
            // within the same assembly.
            #endregion

            #region Q3
            // Add a public string Title; field to Book.
            // Set it and print it from Main.

            //Book book = new Book();

            //Console.WriteLine(book.Title);
            #endregion

            #region Q4
            // Declare an enum Genre { Fiction, NonFiction, Science }.
            // Add a Genre property to Book, assign it Genre.Science, and print it.
            //Book book = new Book();

            //book.BookGenre = Book.Genre.Science;

            //Console.WriteLine(book.BookGenre);
            #endregion

            #region Q5
            // Using the Genre enum above, print the underlying int value of
            // Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.


            //Console.WriteLine((int)Book.Genre.Fiction);
            //Console.WriteLine((int)Book.Genre.NonFiction);
            //Console.WriteLine((int)Book.Genre.Science);
            #endregion


            #region Q6
            // Given int genreNumber = 1;, cast it into a Genre value and print the result.

            //int genreNumber = 1;
            //Book.Genre genre = (Book.Genre)genreNumber;

            //Console.WriteLine(genre);

            #endregion

            #region Q7
            // Given Genre genre = Genre.Fiction;,
            // convert it into a string using ToString() and print it.

            //Book.Genre genre2 = Book.Genre.Fiction;
            //string genreString = genre2.ToString();

            //Console.WriteLine(genreString);

            #endregion

            #region Q8
            // Given string genreText = "Science";,
            // convert it into a Genre value using Enum.Parse() and print the result.

            //string genreText = "Science";

            //Book.Genre parsedGenre =
            //    (Book.Genre)Enum.Parse(typeof(Book.Genre), genreText);

            //Console.WriteLine(parsedGenre);

            #endregion


            #region Q9
            // Given string genreText = "Mystery"; (not a valid Genre value),
            // use Enum.TryParse() to attempt the conversion.
            // Print "Unknown genre" if it fails.

            string genreText2 = "Mystery";

            bool success = Enum.TryParse(
                genreText2, out Book.Genre result);

            if (success)
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }

            
            #endregion
        }
    }
}
