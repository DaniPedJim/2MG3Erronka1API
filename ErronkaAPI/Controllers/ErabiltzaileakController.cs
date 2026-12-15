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
            string pass = BCrypt.Net.BCrypt.HashPassword(dto.Pasahitza.ToString());
            var era = _repo.Lortu(pass);
            if (Bihurketak.ErabiltzaileaDTOra(era) == null)
            {
                return Error(400, "BAD_REQUEST", "Pasahitza ez da existitzen");
            }

            return Success(Bihurketak.ErabiltzaileaDTOra(era), 200);
        }
        [HttpGet]
        public IActionResult ErabiltzaileGuztiakAtera()
        {
            var erabiltzaileak = _repo.GuztiakLortu().Select(Bihurketak.ErabiltzaileaDTOra).ToList();
            return SuccessList(erabiltzaileak, 200);
        }
    }
}
