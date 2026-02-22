# Registrar um Service novo

Primeiro passo, criar um service novo,

Tera namespace (package que ela fica dentro), no caso deste projeto: namespace LibraryApi.Services;
Tera db context injetado (injeção de dependência no construtor e salva como atributo),
Db context tera a dependência externa -> using Microsoft.EntityFrameworkCore;
Lembrar de adicionar ao projeto caso primeira vez

Metodos async -> Retornam uma Task<type>, parecido com Promise<type> do js

# Injeção de Dependência do Context Db

_context é um atributo privado da classe service

```bash
  private readonly AppDbContext _context 

  public BookService(AppDbContext context)
  {
    _context = context;
  }
```

# Get All Simples

Esse getAll recebe os livros como Entity do banco de dados
e cria Dtos de resposta para cada um transformando eles em
uma lista e depois  retornando ao usuário

```bash
  public async Task<List<BookResponse>> GetBooks()
  {
    return await _context.Books
      .Select(b => new BookResponse(b.Id, b.Title, b.Author, b.IsAvailable))
      .ToListAsync();
  }
```

# Create Simples

Esse create recebe um request de create dto, instancia uma entity a partir dos atributos
adiciona a entidade à tabela e manda salvar, por fim após salvar as mudanças, retorna um
novo dto de resposta de livro, a partir dos atributos da entity que acabou de salvar

```bash
  public async Task<BookResponse> CreateBook(CreateBookRequest createDto)
  {
    var book = new Book(createDto.Title, createDto.Author);
    _context.Books.Add(book);
    await _context.SaveChangesAsync();
    return new BookResponse(book.Id, book.Title, book.Author, book.IsAvailable);
  }
```

