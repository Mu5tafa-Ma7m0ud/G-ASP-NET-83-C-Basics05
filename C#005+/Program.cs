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
        }
    }
}
