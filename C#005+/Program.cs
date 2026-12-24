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
        }
    }
}
