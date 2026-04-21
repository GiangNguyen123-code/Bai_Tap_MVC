using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Cần thêm thư viện này

namespace QuanLyHocTap.Models
{
    public class LopHocPhan
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] 
        [Display(Name = "Mã lớp học phần")]
        public string LopHocPhanId { get; set; }

        [Display(Name = "Phòng học")]
        public string PhongHoc { get; set; }

        [Display(Name = "Mã khóa học")]
        public string? KhoaHocId { get; set; }

        [Display(Name = "Khóa học")]
        public virtual KhoaHoc? KhoaHoc { get; set; }

        [Display(Name = "Mã giáo viên")]
        public string? GiaoVienId { get; set; }

        [Display(Name = "Giáo viên")]
        public virtual GiaoVien? GiaoVien { get; set; }

        public virtual ICollection<DangKyLopHoc>? DangKyLopHocs { get; set; }
    }
}