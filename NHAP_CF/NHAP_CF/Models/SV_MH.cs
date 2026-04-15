namespace NHAP_CF.Models
{
    public class SV_MH
    {
        public int Id { get; set; }
        public int SinhVienId { get; set; }
        public SinhVien? SinhVien { get; set; }
        public int MonHocId { get; set; }
        public MonHoc? MonHoc { get; set; }
    }
}
