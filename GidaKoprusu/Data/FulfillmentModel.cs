// GıdaKöprüsü/Data/FulfillmentModel.cs
using System.ComponentModel.DataAnnotations;

public class FulfillmentModel
{
    [Required(ErrorMessage = "Lütfen Adınızı ve Soyadınızı girin.")]
    public string DonorName { get; set; }

    [Required(ErrorMessage = "Lütfen İletişim (Telefon/E-posta) bilginizi girin.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    public string ContactInfo { get; set; }

    [Required(ErrorMessage = "Karşıladığınız miktarı girin.")]
    [Range(1, int.MaxValue, ErrorMessage = "Miktar 1'den büyük olmalıdır.")]
    public int FulfilledQuantity { get; set; }

    public string Notes { get; set; } // Opsiyonel notlar
}