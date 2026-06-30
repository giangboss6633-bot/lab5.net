using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab5_Operator_Invoice
{
    internal class Program
    {
        static List<HangHoa> dsHangHoa = new List<HangHoa>();
        static List<KhachHang> dsKhachHang = new List<KhachHang>();
        static List<HoaDon> dsHoaDon = new List<HoaDon>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== MENU LAB 5 =====");
                Console.WriteLine("1. Bài 1 - Phân số");
                Console.WriteLine("2. Bài 2 - Số nguyên");
                Console.WriteLine("3. Bài 3 - Hàng hóa");
                Console.WriteLine("4. Bài 4 - Hóa đơn");
                Console.WriteLine("5. Bài 5 - Chương trình chính");
                Console.WriteLine("6. Bài 6 - Mở rộng phân số");
                Console.WriteLine("7. Bài 7 - Sản phẩm giảm giá");
                Console.WriteLine("8. Bài 8 - Nhiều hóa đơn");
                Console.WriteLine("9. Bài 9 - Điểm học phần");
                Console.WriteLine("10. Bài 10 - Menu quản lý bán hàng");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn bài: ");

                if (!int.TryParse(Console.ReadLine(), out int chon))
                {
                    Console.WriteLine("Lựa chọn không hợp lệ!");
                    Console.ReadKey();
                    continue;
                }

                Console.Clear();

                switch (chon)
                {
                    case 1: Bai1(); break;
                    case 2: Bai2(); break;
                    case 3: Bai3(); break;
                    case 4: Bai4(); break;
                    case 5: Bai5(); break;
                    case 6: Bai6(); break;
                    case 7: Bai7(); break;
                    case 8: Bai8(); break;
                    case 9: Bai9(); break;
                    case 10: Bai10(); break;
                    case 0: return;
                    default: Console.WriteLine("Chọn sai!"); break;
                }

                Console.WriteLine();
                Console.WriteLine("Nhấn phím bất kỳ để quay lại menu...");
                Console.ReadKey();
            }
        }

        static List<HangHoa> TaoDanhSachHang()
        {
            return new List<HangHoa>
            {
                new HangHoa("H01", "Bàn phím", 250000),
                new HangHoa("H02", "Chuột máy tính", 150000),
                new HangHoa("H03", "Màn hình", 2500000),
                new HangHoa("H04", "USB 32GB", 120000),
                new HangHoa("H05", "Ổ cứng SSD", 1350000)
            };
        }

        static void Bai1()
        {
            Console.WriteLine("===== BÀI 1 - PHÂN SỐ =====");

            PhanSo p1 = new PhanSo(1, 2);
            PhanSo p2 = new PhanSo(3, 4);

            Console.WriteLine($"{p1} + {p2} = {p1 + p2}");
            Console.WriteLine($"{p1} - {p2} = {p1 - p2}");
            Console.WriteLine($"{p1} * {p2} = {p1 * p2}");
            Console.WriteLine($"{p1} / {p2} = {p1 / p2}");
        }

        static void Bai2()
        {
            Console.WriteLine("===== BÀI 2 - SỐ NGUYÊN =====");

            SoNguyen s1 = new SoNguyen(7);
            SoNguyen s2 = new SoNguyen(3);

            Console.WriteLine($"{s1} + {s2} = {s1 + s2}");
            Console.WriteLine($"{s1} - {s2} = {s1 - s2}");
            Console.WriteLine($"{s1} * {s2} = {s1 * s2}");
            Console.WriteLine($"{s1} / {s2} = {s1 / s2}");

            Console.WriteLine($"{s1} có phải số nguyên tố không? {s1.LaNguyenTo()}");
            Console.WriteLine($"{s1} có phải số chẵn không? {s1.LaChan()}");
            Console.WriteLine($"{s1} có phải số lẻ không? {s1.LaLe()}");
        }

        static void Bai3()
        {
            Console.WriteLine("===== BÀI 3 - HÀNG HÓA =====");

            List<HangHoa> dsHang = TaoDanhSachHang();

            Console.WriteLine("DANH SÁCH HÀNG HÓA:");
            foreach (HangHoa h in dsHang)
            {
                Console.WriteLine(h);
            }

            Console.WriteLine();
            Console.WriteLine($"So sánh {dsHang[0].TenHang} > {dsHang[1].TenHang}: {dsHang[0] > dsHang[1]}");
        }

        static void Bai4()
        {
            Console.WriteLine("===== BÀI 4 - HÓA ĐƠN =====");

            List<HangHoa> dsHang = TaoDanhSachHang();

            KhachHang khach = new KhachHang("KH01", "Nguyễn Văn An", "Hà Nội");
            HoaDon hoaDon = new HoaDon("HD01", khach);

            hoaDon.ThemHang(dsHang[0], 2);
            hoaDon.ThemHang(dsHang[2], 1);

            hoaDon.InHoaDon();
        }

        static void Bai5()
        {
            Console.WriteLine("===== BÀI 5 - CHƯƠNG TRÌNH CHÍNH =====");

            List<HangHoa> dsHang = TaoDanhSachHang();

            KhachHang khach = new KhachHang("KH01", "Nguyễn Văn An", "Hà Nội");
            HoaDon hoaDon = new HoaDon("HD01", khach);

            hoaDon.ThemHang(dsHang[0], 2);
            hoaDon.ThemHang(dsHang[2], 1);
            hoaDon.ThemHang(dsHang[4], 1);

            hoaDon.InHoaDon();

            HangHoa hangMax = dsHang.OrderByDescending(x => x.DonGia).First();

            Console.WriteLine();
            Console.WriteLine("HÀNG HÓA CÓ ĐƠN GIÁ CAO NHẤT");
            Console.WriteLine(hangMax);
        }

        static void Bai6()
        {
            Console.WriteLine("===== BÀI 6 - MỞ RỘNG PHÂN SỐ =====");

            List<PhanSo> dsPhanSo = new List<PhanSo>
            {
                new PhanSo(1, 2),
                new PhanSo(3, 4),
                new PhanSo(2, 3),
                new PhanSo(5, 6),
                new PhanSo(4, 8)
            };

            Console.WriteLine("Danh sách phân số ban đầu:");
            foreach (PhanSo ps in dsPhanSo)
            {
                Console.WriteLine($"{ps} = {ps.ChuyenSangSoThuc():0.00}");
            }

            PhanSo p1 = new PhanSo(1, 2);
            PhanSo p2 = new PhanSo(4, 8);

            Console.WriteLine();
            Console.WriteLine("So sánh phân số:");
            Console.WriteLine($"{p1} == {p2}: {p1 == p2}");
            Console.WriteLine($"{p1} != {p2}: {p1 != p2}");
            Console.WriteLine($"{p1} > {p2}: {p1 > p2}");
            Console.WriteLine($"{p1} < {p2}: {p1 < p2}");

            dsPhanSo = dsPhanSo.OrderBy(ps => ps.ChuyenSangSoThuc()).ToList();

            Console.WriteLine();
            Console.WriteLine("Danh sách phân số sau khi sắp xếp tăng dần:");
            foreach (PhanSo ps in dsPhanSo)
            {
                Console.WriteLine($"{ps} = {ps.ChuyenSangSoThuc():0.00}");
            }
        }

        static void Bai7()
        {
            Console.WriteLine("===== BÀI 7 - SẢN PHẨM GIẢM GIÁ =====");

            List<SanPham> dsSanPham = new List<SanPham>
            {
                new SanPham("SP01", "Laptop", 20000000, 10),
                new SanPham("SP02", "Chuột", 300000, 20),
                new SanPham("SP03", "Bàn phím", 800000, 15),
                new SanPham("SP04", "Tai nghe", 1200000, 25),
                new SanPham("SP05", "Màn hình", 4500000, 5)
            };

            Console.WriteLine("Danh sách sản phẩm:");
            foreach (SanPham sp in dsSanPham)
            {
                Console.WriteLine(sp);
            }

            SanPham max = dsSanPham[0];

            foreach (SanPham sp in dsSanPham)
            {
                if (sp > max)
                {
                    max = sp;
                }
            }

            Console.WriteLine();
            Console.WriteLine("Sản phẩm có giá sau giảm cao nhất:");
            Console.WriteLine(max);
        }

        static void Bai8()
        {
            Console.WriteLine("===== BÀI 8 - NHIỀU HÓA ĐƠN =====");

            List<HangHoa> dsHang = TaoDanhSachHang();

            KhachHang kh1 = new KhachHang("KH01", "Nguyễn Văn An", "Hà Nội");
            KhachHang kh2 = new KhachHang("KH02", "Trần Thị Bình", "Hải Phòng");

            HoaDon hd1 = new HoaDon("HD01", kh1);
            hd1.ThemHang(dsHang[0], 2);
            hd1.ThemHang(dsHang[1], 1);

            HoaDon hd2 = new HoaDon("HD02", kh1);
            hd2.ThemHang(dsHang[2], 1);
            hd2.ThemHang(dsHang[4], 1);

            HoaDon hd3 = new HoaDon("HD03", kh2);
            hd3.ThemHang(dsHang[3], 3);
            hd3.ThemHang(dsHang[1], 2);

            List<HoaDon> dsHD = new List<HoaDon> { hd1, hd2, hd3 };

            Console.WriteLine("Danh sách hóa đơn:");
            foreach (HoaDon hd in dsHD)
            {
                Console.WriteLine($"{hd.MaHoaDon} | {hd.KhachHang.TenKhach} | Tổng tiền: {hd.TongTien():N0} VNĐ");
            }

            HoaDon hoaDonMax = dsHD.OrderByDescending(hd => hd.TongTien()).First();

            Console.WriteLine();
            Console.WriteLine("Hóa đơn có tổng tiền cao nhất:");
            hoaDonMax.InHoaDon();

            double tongDoanhThu = dsHD.Sum(hd => hd.TongTien());

            Console.WriteLine();
            Console.WriteLine($"Tổng doanh thu toàn bộ hóa đơn: {tongDoanhThu:N0} VNĐ");

            string maKhachCanTim = "KH01";

            List<HoaDon> hoaDonTheoKhach = dsHD
                .Where(hd => hd.KhachHang.MaKhach.Equals(maKhachCanTim, StringComparison.OrdinalIgnoreCase))
                .ToList();

            Console.WriteLine();
            Console.WriteLine($"Danh sách hóa đơn của khách hàng {maKhachCanTim}:");

            foreach (HoaDon hd in hoaDonTheoKhach)
            {
                Console.WriteLine($"{hd.MaHoaDon} | {hd.KhachHang.TenKhach} | Tổng tiền: {hd.TongTien():N0} VNĐ");
            }
        }

        static void Bai9()
        {
            Console.WriteLine("===== BÀI 9 - ĐIỂM HỌC PHẦN =====");

            List<DiemHocPhan> dsDiem = new List<DiemHocPhan>
            {
                new DiemHocPhan("SV01", "Nguyễn Văn An", 9, 8, 7),
                new DiemHocPhan("SV02", "Trần Thị Bình", 10, 9, 8),
                new DiemHocPhan("SV03", "Lê Văn Cường", 8, 7, 9),
                new DiemHocPhan("SV04", "Phạm Minh Đức", 7, 8, 6),
                new DiemHocPhan("SV05", "Hoàng Thu Hà", 9, 9, 9)
            };

            Console.WriteLine("Danh sách điểm học phần:");
            foreach (DiemHocPhan diem in dsDiem)
            {
                Console.WriteLine(diem);
            }

            DiemHocPhan max = dsDiem[0];

            foreach (DiemHocPhan diem in dsDiem)
            {
                if (diem > max)
                {
                    max = diem;
                }
            }

            Console.WriteLine();
            Console.WriteLine("Sinh viên có điểm cao nhất:");
            Console.WriteLine(max);
        }

        static void Bai10()
        {
            Console.WriteLine("===== BÀI 10 - MENU QUẢN LÝ BÁN HÀNG =====");

            dsHangHoa.Clear();
            dsKhachHang.Clear();
            dsHoaDon.Clear();

            TaoDuLieuMau();

            int chon;

            do
            {
                Console.WriteLine("\n===== MENU QUẢN LÝ BÁN HÀNG =====");
                Console.WriteLine("1. Thêm hàng hóa");
                Console.WriteLine("2. Hiển thị hàng hóa");
                Console.WriteLine("3. Thêm khách hàng");
                Console.WriteLine("4. Hiển thị khách hàng");
                Console.WriteLine("5. Lập hóa đơn");
                Console.WriteLine("6. Thêm hàng vào hóa đơn");
                Console.WriteLine("7. Xóa hàng trong hóa đơn");
                Console.WriteLine("8. In hóa đơn");
                Console.WriteLine("9. Thống kê doanh thu");
                Console.WriteLine("0. Quay lại menu Lab 5");
                Console.Write("Chọn chức năng: ");

                if (!int.TryParse(Console.ReadLine(), out chon))
                {
                    Console.WriteLine("Lựa chọn không hợp lệ!");
                    continue;
                }

                switch (chon)
                {
                    case 1: ThemHangHoa(); break;
                    case 2: HienThiHangHoa(); break;
                    case 3: ThemKhachHang(); break;
                    case 4: HienThiKhachHang(); break;
                    case 5: LapHoaDon(); break;
                    case 6: ThemHangVaoHoaDon(); break;
                    case 7: XoaHangTrongHoaDon(); break;
                    case 8: InHoaDon(); break;
                    case 9: ThongKeDoanhThu(); break;
                    case 0: Console.WriteLine("Quay lại menu Lab 5."); break;
                    default: Console.WriteLine("Chức năng không tồn tại!"); break;
                }

            } while (chon != 0);
        }

        static void TaoDuLieuMau()
        {
            dsHangHoa.Add(new HangHoa("H01", "Bàn phím", 250000));
            dsHangHoa.Add(new HangHoa("H02", "Chuột máy tính", 150000));
            dsHangHoa.Add(new HangHoa("H03", "Màn hình", 2500000));
            dsHangHoa.Add(new HangHoa("H04", "USB 32GB", 120000));
            dsHangHoa.Add(new HangHoa("H05", "Ổ cứng SSD", 1350000));

            dsKhachHang.Add(new KhachHang("KH01", "Nguyễn Văn An", "Hà Nội"));
            dsKhachHang.Add(new KhachHang("KH02", "Trần Thị Bình", "Hải Phòng"));
        }

        static void ThemHangHoa()
        {
            Console.Write("Nhập mã hàng: ");
            string ma = Console.ReadLine() ?? "";

            Console.Write("Nhập tên hàng: ");
            string ten = Console.ReadLine() ?? "";

            Console.Write("Nhập đơn giá: ");
            if (!double.TryParse(Console.ReadLine(), out double donGia) || donGia < 0)
            {
                Console.WriteLine("Đơn giá không hợp lệ!");
                return;
            }

            dsHangHoa.Add(new HangHoa(ma, ten, donGia));
            Console.WriteLine("Thêm hàng hóa thành công.");
        }

        static void HienThiHangHoa()
        {
            Console.WriteLine("\nDANH SÁCH HÀNG HÓA");
            foreach (HangHoa h in dsHangHoa)
            {
                Console.WriteLine(h);
            }
        }

        static void ThemKhachHang()
        {
            Console.Write("Nhập mã khách: ");
            string ma = Console.ReadLine() ?? "";

            Console.Write("Nhập tên khách: ");
            string ten = Console.ReadLine() ?? "";

            Console.Write("Nhập địa chỉ: ");
            string diaChi = Console.ReadLine() ?? "";

            dsKhachHang.Add(new KhachHang(ma, ten, diaChi));
            Console.WriteLine("Thêm khách hàng thành công.");
        }

        static void HienThiKhachHang()
        {
            Console.WriteLine("\nDANH SÁCH KHÁCH HÀNG");
            foreach (KhachHang kh in dsKhachHang)
            {
                Console.WriteLine(kh);
            }
        }

        static void LapHoaDon()
        {
            Console.Write("Nhập mã hóa đơn: ");
            string maHD = Console.ReadLine() ?? "";

            Console.Write("Nhập mã khách hàng: ");
            string maKH = Console.ReadLine() ?? "";

            KhachHang? khach = dsKhachHang
                .FirstOrDefault(kh => kh.MaKhach.Equals(maKH, StringComparison.OrdinalIgnoreCase));

            if (khach == null)
            {
                Console.WriteLine("Không tìm thấy khách hàng!");
                return;
            }

            HoaDon hd = new HoaDon(maHD, khach);
            dsHoaDon.Add(hd);

            Console.WriteLine("Lập hóa đơn thành công.");
        }

        static void ThemHangVaoHoaDon()
        {
            Console.Write("Nhập mã hóa đơn: ");
            string maHD = Console.ReadLine() ?? "";

            HoaDon? hd = dsHoaDon
                .FirstOrDefault(x => x.MaHoaDon.Equals(maHD, StringComparison.OrdinalIgnoreCase));

            if (hd == null)
            {
                Console.WriteLine("Không tìm thấy hóa đơn!");
                return;
            }

            Console.Write("Nhập mã hàng: ");
            string maHang = Console.ReadLine() ?? "";

            HangHoa? hang = dsHangHoa
                .FirstOrDefault(h => h.MaHang.Equals(maHang, StringComparison.OrdinalIgnoreCase));

            if (hang == null)
            {
                Console.WriteLine("Không tìm thấy hàng hóa!");
                return;
            }

            Console.Write("Nhập số lượng: ");
            if (!int.TryParse(Console.ReadLine(), out int soLuong) || soLuong <= 0)
            {
                Console.WriteLine("Số lượng không hợp lệ!");
                return;
            }

            hd.ThemHang(hang, soLuong);
            Console.WriteLine("Thêm hàng vào hóa đơn thành công.");
        }

        static void XoaHangTrongHoaDon()
        {
            Console.Write("Nhập mã hóa đơn: ");
            string maHD = Console.ReadLine() ?? "";

            HoaDon? hd = dsHoaDon
                .FirstOrDefault(x => x.MaHoaDon.Equals(maHD, StringComparison.OrdinalIgnoreCase));

            if (hd == null)
            {
                Console.WriteLine("Không tìm thấy hóa đơn!");
                return;
            }

            Console.Write("Nhập mã hàng cần xóa: ");
            string maHang = Console.ReadLine() ?? "";

            bool ketQua = hd.XoaHang(maHang);

            if (ketQua)
                Console.WriteLine("Xóa hàng thành công.");
            else
                Console.WriteLine("Không tìm thấy hàng trong hóa đơn.");
        }

        static void InHoaDon()
        {
            Console.Write("Nhập mã hóa đơn cần in: ");
            string maHD = Console.ReadLine() ?? "";

            HoaDon? hd = dsHoaDon
                .FirstOrDefault(x => x.MaHoaDon.Equals(maHD, StringComparison.OrdinalIgnoreCase));

            if (hd == null)
            {
                Console.WriteLine("Không tìm thấy hóa đơn!");
                return;
            }

            hd.InHoaDon();
        }

        static void ThongKeDoanhThu()
        {
            double tongDoanhThu = dsHoaDon.Sum(hd => hd.TongTien());

            Console.WriteLine("\nTHỐNG KÊ DOANH THU");
            Console.WriteLine($"Số lượng hóa đơn: {dsHoaDon.Count}");
            Console.WriteLine($"Tổng doanh thu: {tongDoanhThu:N0} VNĐ");

            if (dsHoaDon.Count > 0)
            {
                HoaDon hdMax = dsHoaDon
                    .OrderByDescending(hd => hd.TongTien())
                    .First();

                Console.WriteLine($"Hóa đơn cao nhất: {hdMax.MaHoaDon} - {hdMax.TongTien():N0} VNĐ");
            }
        }
    }
}