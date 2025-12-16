namespace WebApplication1.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SanPham")]
    public partial class SanPham
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Required(ErrorMessage ="Mã sản phẩm không được để trống!")]
        [DisplayName("Mã sản phẩm")]
        public int MaSP { get; set; }

        [StringLength(100)]
        [Required(ErrorMessage = "Tên sản phẩm không được để trống!")]
        [DisplayName("Tên sản phẩm")]
        public string TenSP { get; set; }

        [Required(ErrorMessage = "Số lượng không được để trống!")]
        [DisplayName("Số lượng")]
        public int? SoLuong { get; set; }

        [Required(ErrorMessage = "Đơn giá không được để trống!")]
        [DisplayName("Đơn giá")]
        public decimal? DonGia { get; set; }

        [StringLength(50)]

        [DisplayName("Hình ảnh")]

        public string HinhAnh { get; set; }

        [Required(ErrorMessage = "Tên hãng không được để trống!")]
        [DisplayName("Tên hãng")]
        public int? MaHang { get; set; }

        public virtual HangSanXuat HangSanXuat { get; set; }
    }
}
