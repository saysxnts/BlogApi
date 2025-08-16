// Este arquivo fica na raiz do projeto e não precisa de um namespace

using Microsoft.EntityFrameworkCore;
using BlogApi.Data; // Importa nosso DbContext

var builder = WebApplication.CreateBuilder(args);

// --- Adiciona serviços ao container de injeção de dependência ---

// Registra o DbContext para que ele possa ser usado nos Controllers
builder.Services.AddDbContext<BlogContext>();

builder.Services.AddControllers();
// As duas linhas abaixo são essenciais para o Swagger funcionar
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- Configura o pipeline de requisições HTTP ---

// Este bloco garante que o Swagger UI só será usado em ambiente de desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection(); // Manter comentado para simplificar o teste local

app.UseAuthorization();

app.MapControllers();

app.Run();