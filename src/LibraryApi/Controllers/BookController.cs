// External Dependancies
using Microsoft.AspNetCore.Mvc;
// Internal Dependancies
using LibraryApi.Models.Entities;
using LibraryApi.Models.Dtos;
using LibraryApi.Services;


namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]   // Auto infere "api/book"
public class BookController : ControllerBase
{
    // Dependency injection
    private readonly BookService _bookService;
    public BookController(BookService bookService)
    {
        _bookService = bookService;
    }

    // Post
    [HttpPost]
    // Produz 201, 400 e 500
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BookResponse>> CreateBook(CreateBookRequest createDto)
    {
        var response = await _bookService.CreateBook(createDto);
        return CreatedAtAction(nameof(FindBookById), new { id = response.Id }, response);
    }
    
    // Get all
    [HttpGet]
    // Produz 200 e 500
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<BookResponse>>> GetAllBooks()
    {
        var response = await _bookService.GetAllBooks();
        return Ok(response);
    }

    // Get (by id)
    [HttpGet("{id}")]
    // Produz 200, 404 e 500
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BookResponse>> FindBookById(Guid id)
    {
        var response = await _bookService.FindBookById(id);
        if (response == null)
        {
            // Codigo de erro padronizado
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                detail: $"Não foi possível encontrar o livro com o id {id}",
                title: "Livro não encontrado"
            );
        }
        return Ok(response);
    }

    
}