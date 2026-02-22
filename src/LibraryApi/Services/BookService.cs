using LibraryApi.Models.Entities;
using LibraryApi.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Services;

public class BookService
{
    private readonly AppDbContext _context;

    public BookService(AppDbContext context)
    {
        _context = context;
    }

    // Create book async, returns response Dto from db entity
    public async Task<BookResponse> CreateBook(CreateBookRequest createDto)
    {
        // Instancia o livro (temos uma entity livro no C# agora)
        var bookEntity = new Book(createDto.Title, createDto.Author);

        // Adiciona o livro a lista de livros do Entity Framework
        _context.Books.Add(bookEntity);

        // Sincroniza o banco de dados com o Entity Framework
        await _context.SaveChangesAsync();

        // Instancia um Dto resposta a partir da entidade criada e retorna este Dto
        return new BookResponse(bookEntity.Id, bookEntity.Title, bookEntity.Author, bookEntity.IsAvailiable);
    }

    // Get all books async, returns all books as a List of Dtos
    public async Task<List<BookResponse>> GetAllBooks()
    {
        return await _context.Books.Select(b => 
        new BookResponse(b.Id, b.Title, b.Author, b.IsAvailiable))
        .ToListAsync();
    }

    // Find book by id, return book or null
    public async Task<BookResponse?> FindBookById(Guid id)
    {
        var bookEntity = await _context.Books.FindAsync(id);

        if (bookEntity == null) return null;
        
        return new BookResponse(bookEntity.Id, bookEntity.Title, bookEntity.Author, bookEntity.IsAvailiable);
    }


}
