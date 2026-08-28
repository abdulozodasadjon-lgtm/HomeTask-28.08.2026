namespace Domain;

public class Book: Library
{
    public string? Title;
    public string? Author;
    public int Publication;
    public Book()
    {
    }
    public Book(string title, string author, int publication)
    {
        Title = title;
        Author = author;
        Publication = publication;
    }
}
