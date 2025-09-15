using System;
using System.Collections.Generic;
using System.Linq;

namespace BHXH_QL
{
    public class NguoiLaoDong
    {
        public string MaBHXH;
        public string HoTen;
        public string GioiTinh; // "Nam" hoặc "Nu"
        public DateTime NgaySinh;
        public List<GiaiDoanBHXH> DanhSachDong = new List<GiaiDoanBHXH>();

        public double TongTienDong()
        {
            return DanhSachDong.Sum(g => g.SoThangDong() * g.MucLuong);
        }

        public int TongSoThang()
        {
            return DanhSachDong.Sum(g => g.SoThangDong());
        }

        public double MucBinhQuan()
        {
            int tongThang = TongSoThang();
            return tongThang > 0 ? TongTienDong() / tongThang : 0;
        }

        public double TinhTienBHXH1Lan()
        {
            double Mbqtl = MucBinhQuan();
            int thangTruoc2014 = DanhSachDong.Sum(g =>
            {
                int soThang = 0;
                int thangBD = g.ThangTu, namBD = g.NamTu;
                while (namBD < g.NamDen || (namBD == g.NamDen && thangBD <= g.ThangDen))
                {
                    if (namBD < 2014) soThang++;
                    thangBD++;
                    if (thangBD > 12) { thangBD = 1; namBD++; }
                }
                return soThang;
            });

            int thangSau2014 = TongSoThang() - thangTruoc2014;

            double mucHuong = Mbqtl * ((1.5 * (thangTruoc2014 / 12.0)) + (2 * (thangSau2014 / 12.0)));
            return mucHuong;
        }

        public override string ToString()
        {
            return $"{MaBHXH} - {HoTen} - {GioiTinh} - {NgaySinh:dd/MM/yyyy}";
        }
    }
}
