using EvaluacionWebAPI.BD.Datos;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

//obtener la conexion a la base de datos SQL server
builder.Services.AddDbContext<ApplicationDbContext>(opciones => opciones.UseSqlServer("name=DefaultConnection", b => b.MigrationsAssembly("EvaluacionAPI")));

var app = builder.Build();

app.MapControllers();

app.Run();
