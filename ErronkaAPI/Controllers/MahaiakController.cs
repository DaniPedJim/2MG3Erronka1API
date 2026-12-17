using ErronkaAPI.DTO;
using ErronkaAPI.Modeloak;
using ErronkaAPI.Repositorioak;
using Microsoft.AspNetCore.Mvc;


namespace ErronkaAPI.Controllers
{
    [Route("api/mahaiak")]
    [ApiController]
    public class MahaiakController : BaseApiController
    {
        private readonly MahaiakRepository _repo = new MahaiakRepository();

        
        [HttpGet]
        public IActionResult DenakLortu()
        {
            var mahaiak = _repo.GuztiakLortu();

            List<MahaiaDTO> lista = new List<MahaiaDTO>();
            foreach (Mahaia m in mahaiak)
            {
                lista.Add(Bihurketak.MahaiaDTOra(m));
            }
            return SuccessList(lista, 200);
        }


    }
}
