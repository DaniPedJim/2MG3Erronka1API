using ErronkaAPI.DTO;
using ErronkaAPI.Repositorioak;
using Microsoft.AspNetCore.Mvc;

namespace ErronkaAPI.Controllers
{
    [Route("api/komanda")]
    [ApiController]
    public class KomandakController : BaseApiController
    {
        private readonly KomandaRepository _repo = new KomandaRepository();

        //POST - /api/komanda/
        [HttpPost]
        public IActionResult Sortu([FromBody] KomandaDTO dto)
        {
            if (dto.Bezero_kop <= 0)
            {
                return Error(400, "BAD_REQUEST", "Bezero kopurua 0 baino handiagoa izan behar da");
            }

            var komanda = _repo.Sortu(dto);
            if (komanda == null)
            {
                return Error(400, "BAD_REQUEST", "Mahaia ez dago libre edo ez da existitzen");
            }

            return Created(Bihurketak.KomandaDTOra(komanda), 201);
        }
    }
}