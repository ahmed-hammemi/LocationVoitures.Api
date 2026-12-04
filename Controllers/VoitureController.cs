using LocationVoitures.Api.models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LocationVoitures.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VoitureController : ControllerBase
    {
        public static List<Voiture> Voitures = new List<Voiture>
        {
            new Voiture { Id = 1, name = "toyota", Modele = "Corolla" },
            new Voiture { Id = 2, name = "honda", Modele = "Civic" },
            new Voiture { Id = 3, name = "ford", Modele = "Mustang" }

        };
        [HttpGet("GetVoitures")]
        public ActionResult<IEnumerable<Voiture>> GetVoitures()
        {
            return Ok(Voitures);
        }
        [HttpGet("GetVoitureById/{id}")]
        public ActionResult<Voiture> GetVoitureById(int id)
        {
            var voiture = Voitures.FirstOrDefault(v => v.Id == id);
            if (voiture == null)
            {
                return NotFound();
            }
            return Ok(voiture);
        }
        [HttpPost("AddVoiture")]
            public ActionResult<Voiture> AddVoiture(Voiture voiture)
        {
            voiture.Id = Voitures.Max(v => v.Id) + 1;
            Voitures.Add(voiture);
            return CreatedAtAction(nameof(GetVoitureById), new { id = voiture.Id }, voiture);
        }
        [HttpPut("UpdateVoiture/{id}")]
        public ActionResult<Voiture> UpdateVoiture(int id, Voiture voiture)
        {
            var existingVoiture = Voitures.FirstOrDefault(v => v.Id == id);
            if (existingVoiture == null)
            {
                return NotFound();
            }
            Voitures.Remove(existingVoiture);
            voiture.Id = id;
            Voitures.Add(voiture);
            return Ok(voiture);
        }
        [HttpDelete("DeleteVoiture/{id}")]
        public ActionResult DeleteVoiture(int id)
        {
            var voiture = Voitures.FirstOrDefault(v => v.Id == id);
            if (voiture == null)
            {
                return NotFound();
            }
            Voitures.Remove(voiture);
            return Ok();
        }

    }
}
