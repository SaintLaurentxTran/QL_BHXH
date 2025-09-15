using System;

namespace BHXH_QL
{
    public class GiaiDoanBHXH
    {
        public int ThangTu, NamTu, ThangDen, NamDen;
        public double MucLuong;

        public int SoThangDong()
        {
            return (NamDen - NamTu) * 12 + (ThangDen - ThangTu) + 1;
        }

        public override string ToString()
        {
            return $"{ThangTu}/{NamTu} - {ThangDen}/{NamDen}, Lương: {MucLuong:N0}, Số tháng: {SoThangDong()}";
        }
    }
}
