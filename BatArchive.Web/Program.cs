using BatArchive.Domain.Interfaces;
using BatArchive.Infrastructure.Context;
using BatArchive.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using BatArchive.Application.Services;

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

// Registro dos serviços da camada Application
builder.Services.AddScoped<SagaService>();
builder.Services.AddScoped<FilmeService>();

var app = builder.Build();

// Configuração do ambiente
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Configuração das rotas MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
