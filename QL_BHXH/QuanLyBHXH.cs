using System;
using System.Collections.Generic;
using System.Linq;

namespace BHXH_QL
{
    public class QuanLyBHXH
    {
        public List<NguoiLaoDong> DanhSach = new List<NguoiLaoDong>();

        public QuanLyBHXH()
        {
            // Dummy data để test nhanh
            var a = new NguoiLaoDong
            {
                MaBHXH = "1234567890",
                HoTen = "Nguyen Van A",
                GioiTinh = "Nam",
                NgaySinh = new DateTime(1990, 5, 10),
                DanhSachDong = new List<GiaiDoanBHXH> {
                    new GiaiDoanBHXH { ThangTu=8, NamTu=2020, ThangDen=7, NamDen=2021, MucLuong=34000000 },
                    new GiaiDoanBHXH { ThangTu=9, NamTu=2021, ThangDen=7, NamDen=2024, MucLuong=44000000 }
                }
            };

            var b = new NguoiLaoDong
            {
                MaBHXH = "9876543210",
                HoTen = "Tran Thi B",
                GioiTinh = "Nu",
                NgaySinh = new DateTime(1995, 3, 20)
            };

            DanhSach.Add(a);
            DanhSach.Add(b);
        }

        public void ThemNguoiLaoDong()
        {
            NguoiLaoDong nld = new NguoiLaoDong();
            Console.Write("Nhập mã BHXH (10 số): ");
            nld.MaBHXH = Console.ReadLine();
            Console.Write("Nhập họ tên: ");
            nld.HoTen = Console.ReadLine();
            Console.Write("Nhập giới tính (Nam/Nu): ");
            nld.GioiTinh = Console.ReadLine();
            Console.Write("Nhập ngày sinh (dd/MM/yyyy): ");
            nld.NgaySinh = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", null);
            DanhSach.Add(nld);
            Console.WriteLine("Thêm thành công!");
        }

        public void ThemGiaiDoan()
        {
            Console.Write("Nhập mã BHXH: ");
            string ma = Console.ReadLine();
            var nld = DanhSach.FirstOrDefault(x => x.MaBHXH == ma);
            if (nld == null)
            {
                Console.WriteLine("Không tìm thấy người lao động!");
                return;
            }

            Console.Write("Nhập số giai đoạn K: ");
            int K = int.Parse(Console.ReadLine());
            for (int i = 0; i < K; i++)
            {
                Console.WriteLine($"Giai đoạn {i + 1}: ");
                GiaiDoanBHXH gd = new GiaiDoanBHXH();
                Console.Write("Từ (tháng/năm): ");
                string[] tu = Console.ReadLine().Split('/');
                gd.ThangTu = int.Parse(tu[0]);
                gd.NamTu = int.Parse(tu[1]);
                Console.Write("Đến (tháng/năm): ");
                string[] den = Console.ReadLine().Split('/');
                gd.ThangDen = int.Parse(den[0]);
                gd.NamDen = int.Parse(den[1]);
                Console.Write("Mức lương đóng: ");
                gd.MucLuong = double.Parse(Console.ReadLine());

                if (gd.NamTu > gd.NamDen || (gd.NamTu == gd.NamDen && gd.ThangTu > gd.ThangDen))
                {
                    Console.WriteLine("Lỗi: Thời gian không hợp lệ!");
                    i--; continue;
                }

                bool trungLap = nld.DanhSachDong.Any(g =>
                {
                    DateTime batdau1 = new DateTime(g.NamTu, g.ThangTu, 1);
                    DateTime ketthuc1 = new DateTime(g.NamDen, g.ThangDen, 1);
                    DateTime batdau2 = new DateTime(gd.NamTu, gd.ThangTu, 1);
                    DateTime ketthuc2 = new DateTime(gd.NamDen, gd.ThangDen, 1);
                    return batdau1 <= ketthuc2 && batdau2 <= ketthuc1;
                });

                if (trungLap)
                {
                    Console.WriteLine("Lỗi: Giai đoạn trùng lặp!");
                    i--; continue;
                }

                nld.DanhSachDong.Add(gd);
            }
            Console.WriteLine("Đã thêm giai đoạn đóng BHXH!");
        }

        public void XuatDanhSach()
        {
            Console.WriteLine("\n=== DANH SÁCH NGƯỜI LAO ĐỘNG ===");
            int nam = DanhSach.Count(x => x.GioiTinh.ToLower() == "nam");
            int nu = DanhSach.Count(x => x.GioiTinh.ToLower() == "nu");
            foreach (var nld in DanhSach)
                Console.WriteLine(nld.ToString());
            Console.WriteLine($"Tổng Nam: {nam}, Nữ: {nu}");
        }

        public void XuatDanhSachCoBHXH()
        {
            Console.WriteLine("\n=== DANH SÁCH NGƯỜI LAO ĐỘNG CÓ ĐÓNG BHXH ===");
            foreach (var nld in DanhSach.Where(x => x.DanhSachDong.Count > 0))
            {
                Console.WriteLine($"{nld.HoTen} - Tổng tiền đã đóng: {nld.TongTienDong():N0}");
            }
        }

        public void TinhTienBHXH1Lan()
        {
            Console.WriteLine("\n=== TÍNH TIỀN BHXH 1 LẦN ===");
            foreach (var nld in DanhSach.Where(x => x.DanhSachDong.Count > 0))
            {
                Console.WriteLine($"{nld.HoTen} - Tiền BHXH 1 lần: {nld.TinhTienBHXH1Lan():N0}");
            }
        }
    }
}
