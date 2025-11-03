using Library;

class Program
    {
    static void Main(string[] args)
    {
        // Create new lists that will be used to store books and members
        List<Book> books = new List<Book>();
        List<Member> members = new List<Member>();
        books.Add(new Book ("C# for beginners", "BillGates", "12345678"));
        books.Add(new Book("Ultimate C#", "Microsoft", "87654321"));
        members.Add(new Member(1, "John Doe", "123 Main St", "07586123459"));
        members.Add(new Member(2, "Jane Smith", "456 Oak Ave", "07895645326"));

        foreach (Book book in books)
        {
            book.DisplayInfo();
        }

        foreach (Member member in members)
        {
            member.DisplayInfo();
        }
    }
}
