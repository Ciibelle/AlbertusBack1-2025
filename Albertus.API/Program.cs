using Microsoft.EntityFrameworkCore;
using Albertus.Infrastructure.Data;
using Albertus.Domain.Interfaces;
using Albertus.Domain.Services;
using Albertus.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Configuração do CORS (Cross-Origin Resource Sharing)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()    // Permite requisições de qualquer origem
              .AllowAnyHeader()    // Permite qualquer cabeçalho
              .AllowAnyMethod();   // Permite qualquer método HTTP (GET, POST, PUT, DELETE, etc)
    });
});

// Adiciona serviços ao contêiner

builder.Services.AddControllers(); // Adiciona suporte para controllers (API REST)
builder.Services.AddEndpointsApiExplorer(); // Necessário para expor endpoints minimal APIs no Swagger
builder.Services.AddSwaggerGen(); // Adiciona o gerador de documentação Swagger (OpenAPI)

// Injeção de dependência das interfaces e suas implementações
builder.Services.AddScoped<IUsuarioService, UsuarioService>(); // IUsuarioService usa UsuarioService
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>(); // IUsuarioRepository usa UsuarioRepository

// Configuração do Entity Framework Core com SQL Server, usando a string de conexão do appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Adiciona suporte à documentação OpenAPI
// Pode causar erro se não estiver usando pacote específico
// builder.Services.AddOpenApi();

var app = builder.Build();

// Configura o pipeline HTTP

if (app.Environment.IsDevelopment())
{
    // Em ambiente de desenvolvimento, ativa o Swagger e sua interface web
    // app.MapOpenApi(); // Comentei pois está comentado no seu código, geralmente usado com Swashbuckle ou NSwag
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll"); // Aplica a política CORS definida acima

app.UseHttpsRedirection(); // Redireciona requisições HTTP para HTTPS

app.UseAuthorization(); // Middleware para verificação de autorização (deve vir após UseAuthentication)
app.UseAuthentication(); // Middleware de autenticação JWT ou outros esquemas

app.MapControllers(); // Mapeia automaticamente os controllers para rotas HTTP

app.Run(); // Executa a aplicação