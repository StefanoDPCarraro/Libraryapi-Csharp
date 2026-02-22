namespace LibraryApi.Models.Dtos;

public record CreateBookRequest(string Title, string Author);
public record BookResponse(Guid Id, string Title, string Author, bool IsAvailiable);
public record UpdateBookRequest(string Title, string Author, bool IsAvailiable);