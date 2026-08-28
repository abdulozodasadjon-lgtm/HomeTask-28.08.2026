namespace Domain;

public class Library
{
    public string? Name;
    List<Book> books = new List<Book>(){};
    public Library(){}
    public Library(string name)
    {
        Name = name;
    }
    public void AddBook(Book book)
    {
        books.Add(book);
    }
    public void RemoveBook(Book book)
    {
        books.Remove(book);
    }
    public void SearchBook(string title)
    {
        foreach (Book item in books)
        {
            if(item.Title == title)
            {
                System.Console.WriteLine($"Book Finded: \nTitle: {item.Title}\nAuthor: {item.Author}\nPublication year: {item.Publication}");
            }
        }
    }
    public void GetAllBooks(int cnt)
    {
        foreach (Book item in books)
        {

                System.Console.WriteLine($"Book {cnt}: \nTitle: {item.Title}\nAuthor: {item.Author}\nPublication year: {item.Publication}");
                cnt ++;
        }
    }
}
