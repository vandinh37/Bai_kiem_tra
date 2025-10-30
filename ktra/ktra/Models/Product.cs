using System.ComponentModel.DataAnnotations;

namespace ktra.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc.")]
        [MinLength(3, ErrorMessage = "Tên sản phẩm phải có ít nhất 3 ký tự.")]
        [Display(Name = "Tên sản phẩm")]
        public string Name { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Giá sản phẩm phải lớn hơn 0.")]
        [Display(Name = "Giá (VNĐ)")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Số lượng không được âm.")]
        [Display(Name = "Số lượng tồn")]
        public int Stock { get; set; }

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }
    }
}