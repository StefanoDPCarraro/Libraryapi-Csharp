using Microsoft.EntityFrameworkCore;
using LibraryApi;
using LibraryApi.Services;

// -------------1: PRE-BUILD-------------------

// Builder Padrao
var builder = WebApplication.CreateBuilder(args);

// Adiciona o EntityFramework com PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Adiciona o Swagger no builder
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registra todos os Controllers
builder.Services.AddControllers();

// Registrar Service para Injeção de Dependência
builder.Services.AddScoped<BookService>();

// Builda o app a partir do builder personalizado
var app = builder.Build();

// -----------2: EXECUÇÃO--------------

// Ativa o swagger apenas no Dev
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redireciona HTTP para HTTPS
app.UseHttpsRedirection();

// DEPRECATED: app.UseRouting() -> app.MapControllers() ja faz automaticamente

// Auth
app.UseAuthentication();  //(Quem é o usuário?)
app.UseAuthorization();   //(O que ele pode fazer?)

// Mapeia endpoints ao controllers
app.MapControllers();

app.Run();
