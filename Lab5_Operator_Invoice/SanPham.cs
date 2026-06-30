using System;

namespace Lab5_Operator_Invoice
{
    public class SanPham
    {
        public string MaSP { get; set; } = "";
        public string TenSP { get; set; } = "";
        public double DonGia { get; set; }
        public double TyLeGiamGia { get; set; }

        public SanPham()
        {

        }

        public SanPham(string maSP, string tenSP, double donGia, double tyLeGiamGia)
        {
            MaSP = maSP;
            TenSP = tenSP;
            DonGia = donGia >= 0 ? donGia : 0;

            if (tyLeGiamGia < 0)
                TyLeGiamGia = 0;
            else if (tyLeGiamGia > 100)
                TyLeGiamGia = 100;
            else
                TyLeGiamGia = tyLeGiamGia;
        }

        public double GiaSauGiam()
        {
            return DonGia * (100 - TyLeGiamGia) / 100;
        }

        public static bool operator >(SanPham a, SanPham b)
        {
            return a.GiaSauGiam() > b.GiaSauGiam();
        }

        public static bool operator <(SanPham a, SanPham b)
        {
            return a.GiaSauGiam() < b.GiaSauGiam();
        }

        public override string ToString()
        {
            return $"{MaSP,-6} {TenSP,-20} " +
                   $"{DonGia,10:N0}đ  " +
                   $"{TyLeGiamGia,5}%  " +
                   $"{GiaSauGiam(),10:N0}đ";
        }
    }
}