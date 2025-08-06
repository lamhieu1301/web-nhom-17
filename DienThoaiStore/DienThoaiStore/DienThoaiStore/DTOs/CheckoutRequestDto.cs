using System.ComponentModel.DataAnnotations;

namespace DienThoaiStore.DTOs
{
    public class CheckoutRequestDto
    {
        [Required] public string FullName { get; set; }
        [Required] public string Address { get; set; }
        [Required][Phone] public string PhoneNumber { get; set; }

        [Required] public int DeliveryId { get; set; }  
        [Required] public int PaymentId { get; set; }
        public int? VoucherId { get; set; }
    }
}
