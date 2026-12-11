using CadastroPessoa.Application.Interfaces;
using CadastroPessoa.Application.Services;
using CadastroPessoa.Domain.Interfaces;
using CadastroPessoa.Infra.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IPessoaRepository, PessoaRepository>();
builder.Services.AddScoped<IPessoaService, PessoaService>();

builder.Services.AddScoped<ICidadeRepository, CidadeRepository>();
builder.Services.AddScoped<ICidadeService, CidadeService>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
