using Microsoft.EntityFrameworkCore;
using TarefasApi.Data;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuração dos Serviços (Dependency Injection)
// ADICIONADO: Configuração para forçar JSON em letras minúsculas (camelCase)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CONFIGURAÇÃO DO BANCO DE DADOS:
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// PERMISSÃO PARA O ANGULAR (CORS):
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirAngular",
        policy => policy.WithOrigins("http://localhost:4200")
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

var app = builder.Build();

// 2. Configuração do Pipeline de Execução (Middleware)

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


// ATIVAR A PERMISSÃO DE CORS (Deve vir antes do MapControllers):
app.UseCors("PermitirAngular");

app.UseAuthorization();

app.MapControllers();

app.Run();