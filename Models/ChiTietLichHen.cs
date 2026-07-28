using System.ComponentModel.DataAnnotations;

namespace DoAn1_QLThuCung.Models
{
    public class ChiTietLichHen
    {
        [Key]
        public int ChiTietLichHenId { get; set; }

        public int LichHenId { get; set; }

        public LichHen? LichHen { get; set; }

        public int DichVuId { get; set; }

        public DichVu? DichVu { get; set; }
    }
}
