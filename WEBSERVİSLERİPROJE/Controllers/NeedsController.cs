using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WEBSERVİSLERİPROJE.Data;
using WEBSERVİSLERİPROJE.Models;

namespace WEBSERVİSLERİPROJE.Controllers
{
        [Route("api/[controller]")]
        [ApiController]

        public class NeedsController : ControllerBase
        {
            private readonly AppDbContext _context;

            public NeedsController(AppDbContext context)
            {
                _context = context;
            }

            // POST: api/Needs
            [HttpPost]
            public async Task<ActionResult<Need>> PostNeed(Need need)
            {
                // BeneficiaryId'nin zorunlu olduğunu varsayıyoruz.
                if (need.BeneficiaryId <= 0)
                {
                    return BadRequest("BeneficiaryId alanı zorunludur.");
                }

                // IsFulfilled alanının varsayılan olarak false olduğundan emin olalım (Modelde zaten yaptık, ancak burada tekrar kontrol edebiliriz).
                need.IsFulfilled = false;

                _context.Needs.Add(need);
                await _context.SaveChangesAsync();

                // Yeni oluşturulan kaynağın URL'ini döndürme standardı.
                return CreatedAtAction(nameof(GetNeeds), new { id = need.Id }, need);
            }

            // PUT: api/Needs/fulfill/5
            [HttpPut("fulfill/{id}")]
            public async Task<IActionResult> FulfillNeed(int id)
            {
                var need = await _context.Needs.FindAsync(id);

                if (need == null)
                {
                    return NotFound(); // İhtiyaç bulunamadı
                }

                // İhtiyacı karşılandı olarak işaretle
                need.IsFulfilled = true;

                // Opsiyonel: Karşılanma tarihini eklemek iyi olabilir, ancak şimdilik sadece IsFulfilled'ı güncelleyelim.

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Needs.Any(e => e.Id == id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return NoContent(); // Başarıyla güncellendi, içerik yok (204)
            }

            // GET: api/Needs
            // Sadece karşılanmamış (IsFulfilled == false) ihtiyaçları anonim olarak listeler.
            [HttpGet]
            public async Task<ActionResult<IEnumerable<Need>>> GetNeeds()
            {
                // Sadece IsFulfilled == false olanları çek.
                var needs = await _context.Needs
                    .Where(n => !n.IsFulfilled)
                    .ToListAsync();

                // Dikkat: Beneficiary'nin kişisel bilgileri bu noktada (eğer Need modeline eklenmiş olsaydı bile) 
                // gizlenmeliydi. Şu an sadece Id'yi içerdiği için güvenli.
                // Eğer ismini de ekleseydiniz, Select kullanarak o alanı null veya "Anonim" yapmanız gerekirdi.

                return needs;
            }

        }
}
