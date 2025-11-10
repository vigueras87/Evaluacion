using Microsoft.AspNetCore.Mvc;

namespace EvaluacionWebAPI.Controllers
{
    [ApiController]
    public class AutoresController:ControllerBase
    {
        [HttpGet]
        public string Get()
        {
            return "Autores";
        }
    }
}
