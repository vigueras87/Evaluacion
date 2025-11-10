using Microsoft.AspNetCore.Mvc;

namespace EvaluacionAPI.Controllers
{
    [ApiController]
    [Route("")]

    //Descripcion: Controlador para invocar en la API
    //Creado:Gil Vigueras 
    //Fecha Creacion: 10/11/25
    public class AutoresController : ControllerBase
    {
        //Descripcion: Controlador para validar llamado a la API
        //Creado:Gil Vigueras 
        //Fecha Creacion: 10/11/25
        [HttpGet]
        public string Get()
        {
            return "Autores";
        }
    }
}
