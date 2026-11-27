
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain
{
    [Table("NhanVienDaiThanh")]
    public class NhanVienDaiThanh
    {
        [Key]
        [Column("MaNhanVien")]
        public string MaNhanVien { get; set; } = "";

        public string? MaChamCong { get; set; }

        public string? MaHoSo { get; set; }

        // SQL: nvarchar(100)
        public string? Xuong { get; set; }

        public string? Name { get; set; }

        // SQL: nvarchar(100), không phải datetime
        public string? BirthDate { get; set; }

        public string? DeptCode0 { get; set; }

        public string? DeptName0 { get; set; }

        public string? ChucVu { get; set; }

        public string? GenderName { get; set; }

        public string? Tel { get; set; }
    }
}
