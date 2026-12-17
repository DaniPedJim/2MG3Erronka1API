using ErronkaAPI.DTO;
using ErronkaAPI.Modeloak;
using ErronkaAPI.Repositorioak;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;

namespace ErronkaAPI.Controllers
{
    [Route("api/erabiltzailea")]
    [ApiController]
    public class ErabiltzaileakController : BaseApiController
    {
        private readonly ErabiltzaileaRepository _repo = new ErabiltzaileaRepository();

        //POST - /api/erabiltzailea/
        [HttpPost]
        public IActionResult Login([FromBody] ErabiltzaileaDTO dto)
        {
            var erabiltzaileak = _repo.GuztiakLortu();
            foreach (Erabiltzailea era in erabiltzaileak)
            {
                if (BCrypt.Net.BCrypt.Verify(dto.Pasahitza, era.Pasahitza))
                {
                    return Success(Bihurketak.ErabiltzaileaDTOra(era), 200);
                }
            }
            return Error(400, "BAD_REQUEST", "Pasahitza ez da existitzen");
        }
        //GET - /api/erabiltzailea/
        [HttpGet]
        public IActionResult DenakLortu()
        {
            var erabiltzaileak = _repo.GuztiakLortu();
            if (erabiltzaileak != null)
            {
                //Asi sirve o hay que poner un Bihurketa solo para las listas?
                List<ErabiltzaileaDTO> lista = new List<ErabiltzaileaDTO>();
                foreach (Erabiltzailea era in erabiltzaileak)
                {
                    lista.Add(Bihurketak.ErabiltzaileaDTOra(era));
                }
                return SuccessList(lista, 200);
            }
            return Error(400, "BAD_REQUEST", "Erabiltzailerik ez dira aurkitu");
        }
        //DELETE - /api/erabiltzailea/5/
        [HttpDelete("{id:int}")]
        public IActionResult Ezabatu(int id)
        {
            bool ezabatuta = _repo.Ezabatu(id);
            if (ezabatuta)
            {
                return Success<object>(null, 200, "Zuzen ezabaty da");
            }
            return NotFoundError("Ez dago erabiltzaile hori");
        }
        //PATCH - /api/erabiltzailea/
        [HttpPatch]
        public IActionResult Eguneratu([FromBody] ErabiltzaileaDTO dto)
        {
            Erabiltzailea zaharra = _repo.Lortu(dto.Id);
            if (dto.Izena != null) zaharra.Izena = dto.Izena;
            if (dto.Rol != null) zaharra.Rol = dto.Rol;
            if (dto.Pasahitza != null) zaharra.Pasahitza = BCrypt.Net.BCrypt.HashPassword(dto.Pasahitza);

            if (_repo.Eguneratu(zaharra))
            {
                return Success<object>(null, 200, "Zuzen eguneratu da");
            }
            return Error(400, "BAD_REQUEST", "Ezin izan da erabiltzailea aldatu");
        }
        //POST - /api/erabiltzailea/sortu/
        [HttpPost("sortu")]
        public IActionResult Sortu([FromBody] ErabiltzaileaDTO dto)
        {
            var sorrera = _repo.Sortu(Bihurketak.ErabiltzaileaModelora(dto));
            return Created(Bihurketak.ErabiltzaileaDTOra(sorrera), 201);
        }
    }
}
