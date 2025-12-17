using System.ComponentModel.DataAnnotations;
namespace WEBSERVİSLERİPROJE.Models
{
    public class Need
    {
        [Key]

        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } // Örn: 10 Kilo Pirinç

        [StringLength(500)]
        public string Description { get; set; } // İhtiyaç açıklaması

        public int Quantity { get; set; } // İstenen miktar

        public int Urgency { get; set; } // 1-10 arası aciliyet derecesi

        public bool IsFulfilled { get; set; } = false; // İhtiyaç karşılandı mı?

        public int BeneficiaryId { get; set; } // İhtiyacı talep eden kişi

    }
}
