using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3_0
{
    public class HocVien
    {
        private double _diem;

        public string Ma { get; set; } = "";
        public string HoTen { get; set; } = "";
        public double Diem 
        { 
            get => _diem;
            set 
            {
                if (value is < 0 or > 10)
                    throw new ArgumentOutOfRangeException(nameof(value),"Điểm phải từ 0 đến 10");
                _diem = value;
            } 
        }
        public string XepLoai() => _diem >= 5 ? "Đạt" : "Rớt";
        public override string ToString() => $"{Ma} - {HoTen} - {_diem:F1}";

    }
}
