using ErronkaAPI.DTO;
using ErronkaAPI.Repositorioak;
using Microsoft.AspNetCore.Mvc;

namespace ErronkaAPI.Controllers
{
    [Route("api/erabiltzailea")]
    [ApiController]
    public class ErabiltzaileakController : BaseApiController
    {
        private readonly ErabiltzaileaRepository _repo = new ErabiltzaileaRepository();

        [HttpPost]
        public IActionResult Login([FromBody] ErabiltzaileaDTO dto)
        {
            var era = _repo.Lortu(dto.Pasahitza);
            if (Bihurketak.ErabiltzaileaDTOra(era) == null)
            {
                return Error(400, "BAD_REQUEST", "Pasahitza ez da existitzen");
            }

            return Success(Bihurketak.ErabiltzaileaDTOra(era), 200);
        }
    }
}
