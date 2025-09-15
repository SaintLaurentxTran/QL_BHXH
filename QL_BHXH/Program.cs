using System;

namespace BHXH_QL
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            QuanLyBHXH ql = new QuanLyBHXH();
            while (true)
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1. Thêm người lao động");
                Console.WriteLine("2. Thêm giai đoạn đóng BHXH");
                Console.WriteLine("3. Xuất danh sách và thống kê");
                Console.WriteLine("4. Xuất danh sách có BHXH và tổng tiền đã đóng");
                Console.WriteLine("5. Tính tiền BHXH 1 lần");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine();

                switch (chon)
                {
                    case "1": ql.ThemNguoiLaoDong(); break;
                    case "2": ql.ThemGiaiDoan(); break;
                    case "3": ql.XuatDanhSach(); break;
                    case "4": ql.XuatDanhSachCoBHXH(); break;
                    case "5": ql.TinhTienBHXH1Lan(); break;
                    case "0": return;
                    default: Console.WriteLine("Chọn sai!"); break;
                }
            }
        }
    }
}
