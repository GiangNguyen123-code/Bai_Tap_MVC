using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyHocTap.Models
{
    public class DangKyLopHoc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string DangKyId { get; set; }

        [Display(Name = "Ngày đăng ký")]
        [DataType(DataType.Date)]
        public DateTime NgayDangKy { get; set; } = DateTime.Now; 

        // Khóa ngoại kết nối tới Sinh Viên
        [Display(Name = "Sinh viên")]
        public string? SinhVienId { get; set; }
        public virtual SinhVien? SinhVien { get; set; }

        // Khóa ngoại kết nối tới Lớp Học Phần
        [Display(Name = "Lớp học phần")]
        public string? LopHocPhanId { get; set; }
        public virtual LopHocPhan? LopHocPhan { get; set; }
    }
}