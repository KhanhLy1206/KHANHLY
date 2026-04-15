using System.ComponentModel.DataAnnotations;

namespace NHAP_CF.Models
{
    public class MonHoc
    {
        public int Id {  get; set; }
        public String TenMH { get; set; }
        public List<SV_MH> sV_MHs { get; set; }
    }
}
