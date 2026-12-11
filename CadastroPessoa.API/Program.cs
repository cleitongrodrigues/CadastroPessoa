using CadastroPessoa.Application.Interfaces;
using CadastroPessoa.Application.Services;
using CadastroPessoa.Domain.Interfaces;
using CadastroPessoa.Infra.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IPessoaRepository, PessoaRepository>();
builder.Services.AddScoped<IPessoaService, PessoaService>();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
