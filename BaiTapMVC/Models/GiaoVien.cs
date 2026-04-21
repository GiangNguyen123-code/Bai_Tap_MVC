using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; 

namespace QuanLyHocTap.Models
{
    public class GiaoVien
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] 
        [Display(Name = "Mã giáo viên")]
        public string GiaoVienId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên giáo viên")]
        [Display(Name = "Họ và tên")]
        public string HoTen { get; set; }

        [Display(Name = "Chuyên môn")]
        public string ChuyenMon { get; set; }

        // Quan hệ: Một giáo viên dạy nhiều lớp học phần
        public virtual ICollection<LopHocPhan>? LopHocPhans { get; set; }
    }
}