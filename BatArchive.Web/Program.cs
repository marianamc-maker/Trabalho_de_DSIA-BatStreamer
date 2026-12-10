
using BatArchive.Domain.Interfaces;
using BatArchive.Infrastructure.Context;
using BatArchive.Infrastructure.Repositories;
using BatArchive.Application.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Configuração do MVC
builder.Services.AddControllersWithViews();

// Configuração do PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString(
            "DefaultConnection"
        )
    )
);

// Registro dos repositórios
builder.Services.AddScoped(
    typeof(IRepository<>),
    typeof(Repository<>)
);

builder.Services.AddScoped<ISagaRepository, SagaRepository>();
builder.Services.AddScoped<IFilmeRepository, FilmeRepository>();

// Registro dos serviços
builder.Services.AddScoped<SagaService>();
builder.Services.AddScoped<FilmeService>();

// Configuração da API e Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "BatArchive API",
        Version = "v1",
        Description = "API REST para gerenciamento dos filmes do Batman."
    });
});

var app = builder.Build();

// Configuração do ambiente
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

// Swagger
app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "BatArchive API v1"
    );

    options.DocumentTitle = "BatArchive API";
});

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Rotas da API REST
app.MapControllers();

// Rotas MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
