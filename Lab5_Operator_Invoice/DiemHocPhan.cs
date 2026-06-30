using System;

namespace Lab5_Operator_Invoice
{
    public class DiemHocPhan
    {
        public string MaSV { get; set; } = "";
        public string HoTen { get; set; } = "";
        public double DiemChuyenCan { get; set; }
        public double DiemGiuaKy { get; set; }
        public double DiemCuoiKy { get; set; }

        public DiemHocPhan()
        {
        }

        public DiemHocPhan(string maSV, string hoTen, double diemChuyenCan, double diemGiuaKy, double diemCuoiKy)
        {
            MaSV = maSV;
            HoTen = hoTen;
            DiemChuyenCan = KiemTraDiem(diemChuyenCan);
            DiemGiuaKy = KiemTraDiem(diemGiuaKy);
            DiemCuoiKy = KiemTraDiem(diemCuoiKy);
        }

        private double KiemTraDiem(double diem)
        {
            if (diem < 0) return 0;
            if (diem > 10) return 10;
            return diem;
        }

        public double DiemTongKet()
        {
            return DiemChuyenCan * 0.1 + DiemGiuaKy * 0.3 + DiemCuoiKy * 0.6;
        }

        public static bool operator >(DiemHocPhan a, DiemHocPhan b)
        {
            return a.DiemTongKet() > b.DiemTongKet();
        }

        public static bool operator <(DiemHocPhan a, DiemHocPhan b)
        {
            return a.DiemTongKet() < b.DiemTongKet();
        }

        public override string ToString()
        {
            return $"{MaSV,-10} | {HoTen,-20} | CC: {DiemChuyenCan,4} | GK: {DiemGiuaKy,4} | CK: {DiemCuoiKy,4} | Tổng kết: {DiemTongKet():0.00}";
        }
    }
}