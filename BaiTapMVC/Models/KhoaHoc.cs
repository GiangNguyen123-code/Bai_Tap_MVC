using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; 

namespace QuanLyHocTap.Models
{
    public class KhoaHoc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] 
        [Display(Name = "Mã khóa học")]
        public  string KhoaHocId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên khóa học")]
        [Display(Name = "Tên khóa học")]
        public string TenKhoaHoc { get; set; }

        [Range(1, 10, ErrorMessage = "Số tín chỉ phải từ 1 đến 10")]
        [Display(Name = "Số tín chỉ")]
        public int SoTinChi { get; set; }

        // Quan hệ: Một khóa học có nhiều lớp học phần
        public virtual ICollection<LopHocPhan>? LopHocPhans { get; set; }
    }
}