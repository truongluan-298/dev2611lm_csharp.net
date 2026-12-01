using System;
using System.Collections.Generic;
using System.Text;

namespace Homework
{
    internal class HinhChuNhat
    {
        public HinhChuNhat(double _chieuDai, double _chieuRong) 
        {
            this.ChieuDai = _chieuDai;
            this.ChieuRong = _chieuRong;
        }
        public double ChieuDai
        {
            get;
            set => field = value > 0 ? value : throw new ArgumentOutOfRangeException(nameof(value));
        }
        public double ChieuRong
        {
            get;
            set => field = value > 0 ? value : throw new ArgumentOutOfRangeException(nameof(value));
        }
        public double ChuVi() => 2 * (ChieuDai + ChieuRong);

        public double DienTich() => ChieuDai * ChieuRong;

        public bool LaHinhVuong => ChieuDai == ChieuRong;
        public override string ToString() => $"Hình chữ nhật {ChieuDai} x {ChieuRong}: diện tích = {DienTich()}, chu vi = {ChuVi()}, hình vuông? {LaHinhVuong}";
    }
}
