namespace LibraryApi.Models.Entities;

public class Book
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public string Author { get; private set; }
    public bool IsAvailiable { get; private set; }

    public Book(string title, string author)
    {
        Id = Guid.NewGuid();
        Title = title;
        Author = author;
        IsAvailiable = true;
    }

    public void Lend()
    {
        if (!IsAvailiable)
            throw new Exception("Este livro já esta emprestado");

        IsAvailiable = false;
    }

    public void Return()
    {
        IsAvailiable = true;
    }
}
