using ErronkaAPI.DTO;
using ErronkaAPI.Repositorioak;
using Microsoft.AspNetCore.Mvc;

namespace ErronkaAPI.Controllers
{
    [Route("api/mahaia")]
    [ApiController]
    public class MahaiakController : BaseApiController
    {
        private readonly MahaiaRepository _repo = new MahaiaRepository();

        [HttpGet]
        public IActionResult Zerrenda()
        {
            var mahaiak = _repo.Zerrenda().Select(m => Bihurketak.MahaiaDTOra(m)).ToList();
            return SuccessList(mahaiak, 200);
        }
    }
}
