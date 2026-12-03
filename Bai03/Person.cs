using System;
using System.Collections.Generic;
using System.Text;

namespace Bai03
{
    public class Person
    {
        public Person(string maSo, string hoTen, string khoa)
        {
            MaSo = maSo;
            HoTen = hoTen;
            Khoa = khoa;
        }

        public string MaSo { get; set; }
        public string HoTen { get; set; }
        public string Khoa { get; set; }

    
    }
    public class Student : Person
    {
        public double DiemTB { get; set; }
        public string? SoDienThoai { get; set; }
    }
}
