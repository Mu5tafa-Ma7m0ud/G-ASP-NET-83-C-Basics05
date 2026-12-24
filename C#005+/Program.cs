namespace C_005_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();
            #region Question01
            // Question 1
            // Add a private string password = "secret"; field to a Book class.
            // Try to print it from Main (outside the class). What happens, and why?
            // Answer: compile error, because private members are accessible
            // only inside their own class.
            // Uncommenting the next line gives compile error
            // Console.WriteLine(book.password);
            #endregion
            #region Question02
            // Question 2
            // Add an internal int copiesInStock = 5; field to Book.
            // Print it from Main. Does it compile? Why?
            // Answer: yes, because internal members are accessible anywhere
            // in the same assembly.
            Console.WriteLine(book.copiesInStock);
            #endregion
            #region Question03
            // Question 3
            // Add a public string Title; field to Book. Set it and print it from Main.
            book.Title = "Clean Code";
            Console.WriteLine(book.Title);
            #endregion
            #region Question04
            // Question 4
            // Declare an enum Genre { Fiction, NonFiction, Science }.
            // Add a Genre property to Book, assign it Genre.Science, and print it.
            // (The enum and the property are declared above.)
            book.Genre = Genre.Science;
            Console.WriteLine(book.Genre);                  // Science
            #endregion
            #region Question05
            // Question 5
            // Using the Genre enum above, print the underlying int value of
            // Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.
            Console.WriteLine((int)Genre.Fiction);          // 0
            Console.WriteLine((int)Genre.NonFiction);       // 1
            Console.WriteLine((int)Genre.Science);          // 2
            #endregion
            #region Question06
            // Question 6
            // Given int genreNumber = 1;, cast it into a Genre value and print the result.
            int genreNumber = 1;
            Genre fromNumber = (Genre)genreNumber;
            Console.WriteLine(fromNumber);                  // NonFiction
            #endregion
            #region Question07
            // Question 7
            // Given Genre genre = Genre.Fiction;, convert it into a string
            // using ToString() and print it.
            Genre genre = Genre.Fiction;
            string genreName = genre.ToString();
            Console.WriteLine(genreName);                   // Fiction
            #endregion
            #region Question08
            // Question 8
            // Given string genreText = "Science";, convert it into a Genre value
            // using Enum.Parse() and print the result.
            string genreText = "Science";
            Genre parsed = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(parsed);                      // Science
            #endregion
            #region Question09
            // Question 9
            // Given string genreText = "Mystery"; (not a valid Genre value),
            // use Enum.TryParse() to attempt the conversion.
            // Print "Unknown genre" if it fails.
            // (Variable renamed: genreText is already declared above.)
            string invalidText = "Mystery";
            if (Enum.TryParse(invalidText, out Genre result))
                Console.WriteLine(result);
            else
                Console.WriteLine("Unknown genre");         // Unknown genre
            #endregion
        }
    }
}
