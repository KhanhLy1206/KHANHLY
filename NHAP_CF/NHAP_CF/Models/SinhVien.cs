using System.ComponentModel.DataAnnotations;

namespace NHAP_CF.Models
{
    public class SinhVien
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Nhập tên sinh viên")]
        public string Name { get; set; } = "";
        public List<SV_MH> sV_MHs { get; set; } = new List<SV_MH>();
    }
}
