namespace GidaKoprusu.Data
{
    public class NeedItem
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public int Quantity { get; set; }

        public int Urgency { get; set; }

        public bool IsFulfilled { get; set; } = false;

        // BeneficiaryId'yi gösteriyoruz ama ön yüzde anonim olarak kalacak.
        public int BeneficiaryId { get; set; }
    }
}
