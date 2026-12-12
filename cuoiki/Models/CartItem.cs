namespace WebBanTraSua.Models
{
    public class CartItem
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public decimal GiaTien { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien => GiaTien * SoLuong;
    }
}