using System;
using System.ComponentModel.DataAnnotations;
using DienThoaiStore.Models.Enums;

namespace DienThoaiStore.DTOs
{
    public class VoucherCreateDto
    {
        public string Code { get; set; } = string.Empty;

        public int PromotionID { get; set; }

        public int Quantity { get; set; }

        public bool IsActive { get; set; } = true;
    }

}
