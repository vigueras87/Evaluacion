using Microsoft.EntityFrameworkCore;
using EvaluacionWebAPI.Entidades.Entidades;

namespace EvaluacionWebAPI.BD.Datos
{
    //Descripcion: Clase para realizar la conectidad y migracion desde la solucion a SQL
    //Creado:Gil Vigueras 
    //Fecha Creacion: 10/11/25
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        { }
        

        //Creacion de la tabla Autores
        public DbSet<Autor> Autores { get; set; }
    }
}
