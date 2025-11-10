using System.ComponentModel.DataAnnotations;

namespace EvaluacionWebAPI.Entidades.Entidades
{

    //Descripcion: Clase base para la tabla Autor
    //Creado:Gil Vigueras 
    //Fecha Creacion: 10/11/25 
    public class Autor
    {
        [Key]
        public int IdAutor { get; set; }
        [Required]
        public required string Nombre { get; set; }
        
        public DateTime FechaCreacion { get; set; }
    }
}
