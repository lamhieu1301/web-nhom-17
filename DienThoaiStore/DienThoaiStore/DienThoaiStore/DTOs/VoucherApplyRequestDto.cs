namespace DienThoaiStore.DTOs
{
    public class VoucherApplyRequestDto
    {
        public string VoucherCode { get; set; }
        public decimal OrderTotal { get; set; }
        public int UserId { get; set; }
    }
}
