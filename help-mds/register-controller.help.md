# Registrar um Controller novo

Primeiro passo, criar um controller novo,

Tera namespace, nesse caso -> namespace LibraryApi.Controllers;
Usara a dependência externa -> using Microsoft.AspNetCore.Mvc;
Esta dependência externa já é automaticamente adicionada ao projeto pela
primeira linha do csproj -> <Project Sdk="Microsoft.NET.Sdk.Web">

# Cabeçalhos

Antes da classe do controller temos que incluir headers que informem ao nosso
compilador que a classe é um controller e em qual rota ele ficará

```bash
[ApiController]                // -> Denota que é um controller
[Route("api/[controller]")]    // -> Denota a rota, [controller] puxa o nome automaticamente da classe,
                               // No caso de BookController teremos api - book como rota raiz
```

# Declaração da Classe e Injeção de dependência

Por convenção todo Controller do C# segue uma nomeclatura simples,
{nome} + Controller, isso ajuda a auto mapear as rotas.

Além disso todo controller estende a abstração ControllerBase.

Por fim nesta arquitetura injetamos o Service no controller, que pode ser feito adicionando 
ele como atributo privado e readonly, recebendo no construtor e linkando ao atributo

```bash
public class BookController : ControllerBase
{
    private readonly BookService _bookService;

    public BookController(BookService bookService)
    {
        _bookService = bookService;
    }
}
```

# Criando uma rota e um método

É possível criar uma rota usando os decorators no seguinte padrão:

[Http + {Operação Rest}]

O cabeçalho é declarado com um método public async, que retorna:
Task<ActionResult<ResponseDto>>

Podemos então criar uma variável genérica response e atribuir a ela o resultado
da chamada ao Service, lembrando de passar os parâmetros para o request caso existirem.

```bash
[HttpPost]
public async Task<ActionResult<BookResponse>> Create(CreateBookRequest request)
{
    var response = await _bookService.CreateBookAsync(request);
}

[HttpGet]
public async Task<ActionResult<List<BookResponse>>> GetAll()
{
    var books = await _bookService.GetBooksAsync();
}
```

# Retornando um método no Controller

Com visto no último bloco, um método do Controller tem o tipo de retorno:
Task<ActionResult<ResponseDto>>

Onde:
Task<Type> serve como Promise<Type>
ActionResult<Type> serve para encapsular a resposta REST (status code por ex)
E <ResponseDto> terá o Dto que expomos a quem consumir

Na linha do return devemos passar StatusCode(Content), casos específicos como o POST
que retornam Create por exemplo precisam de mais parâmetros para seguir as convenções
de uma REST Api, como por exmeplo um Create apontar para o FindById do objeto depois.

nameof(FindById)         -> Método para achar o objeto
new { id = response.Id } -> Parâmetros para o método achar o objeto
response                 -> Objeto criado e retornado

No caso de queries apenas um Ok(result) já serve
```bash
return CreatedAtAction(nameof(FindById), new { id = response.Id }, response);

return Ok(result)
```

# Adicionar Controller ao Program.cs

[Pre-Build]
Dado que o usuário cria um builder no Program.cs, ele precisaria adicionar os Controllers no build,
isto precisa ser feito apenas uma vez para registrar todos controllers automaticamente.

```bash
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
```

[Pos-Build - Pre-Runtime]
Adicionando os Controllers no builder precisamos apenas adicionar no aplicativo em runtime
os Controllers, dado que o usuário criou um app a partir de builder, usamos o comando.

```bash
var app = builder.Build();

app.MapControllers();

app.Run();
```

Com isso os controllers devem funcionar perfeitamente, permitindo a construção da aplicação,
se ainda assim tiver mais dúvidas diriga-se aos detalhes abaixo

# Mais detalhes

## Rotas

Rotas, por default ficam na root do controller, para adicionar uma path use params:

A rota abaixo será em "api/book/retirar"

```bash
[HttpPost("retirar")]
```

É possível também receber parâmetros na rota, como por exemplo abaixo:

A rota ira ouvir "api/book/:id"
Um exemplo seria "api/book/7", que repassaria id = 7

```bash
[HttpGet("{id}")]
```

## Status Codes

Status Codes podem ser utilizados também para indicar erros, o jeito padrão de mandar um StatusCode é assim:

```bash
// Erro
return StatusCode(codeNumber, "Error Message");=
return StatusCode(500, "Erro interno no servidor");

// Sucesso
return StatusCode(codeNumber, result);
return StatusCode(200, result);
```






