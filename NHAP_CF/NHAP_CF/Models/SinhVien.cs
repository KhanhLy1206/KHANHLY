namespace NHAP_CF.Models
{
    public class SinhVien
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<SV_MH> sV_MHs { get; set; }
    }
}
