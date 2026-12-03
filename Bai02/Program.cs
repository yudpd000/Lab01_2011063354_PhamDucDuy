using Bai02;

Console.OutputEncoding = System.Text.Encoding.UTF8;
List<Student> danhSach = new List<Student>();
bool tiepTuc = true;
while (tiepTuc)
{
    Console.WriteLine("===== QUẢN LÝ SINH VIÊN =====\n");
    Console.WriteLine("1. Thêm sinh viên");
    Console.WriteLine("2. Xuất danh sach sinh viên");
    Console.WriteLine("3. Tìm kiếm theo họ tên (gần đúng)");
    Console.WriteLine("4. Lọc theo khoa");
    Console.WriteLine("5. Sắp xếp theo điểm trung binh (giảm dần)");
    Console.WriteLine("6. Thống kê theo khoa");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn chức năng: ");
    string? luaChon = Console.ReadLine();
    switch (luaChon)
    {
        case "1": ThemSinhVien(); break;
        case "2": XuatDanhSach(danhSach); break;
        case "3": TimKiemTheoHoTen(); break;
        case "4": LocTheoKhoa(); break;
        case "5": SapXepTheoDiemTB(); break;
        case "6": ThongKeTheoKhoa(); break;
        case "0": tiepTuc = false; break;
        default: Console.WriteLine("\nLựa chọn không hợp lệ!\n"); break;
    }
    
}

void ThemSinhVien()
{
    Console.WriteLine("\n--- THÊM SINH VIÊN ---");

    Console.Write("MSSV: ");
    string maSo = Console.ReadLine();

    Console.Write("Họ tên: ");
    string hoTen = Console.ReadLine();

    Console.Write("Khoa: ");
    string khoa = Console.ReadLine();

    double diemTB = NhapSoThuc("Điểm trung binh (0-10): ", 0, 10);

    Console.Write("Số điện thoại (có thể bỏ trống): ");
    string sdtInput = Console.ReadLine();
    string? soDienThoai = string.IsNullOrWhiteSpace(sdtInput) ? null :sdtInput;

    danhSach.Add(new Student(maSo, hoTen, khoa, diemTB, soDienThoai));
    Console.WriteLine("\n=> Thêm sinh viên thành công!\n");
}
void XuatDanhSach(IEnumerable<Student> ds)
{
    Console.WriteLine("\n--- DANH SÁCH SINH VIÊN ---\n");
    if (!ds.Any())
    {
        Console.WriteLine("(Không có dữ liệu)\n");
        return;
    }
    foreach (var sv in ds)
        Console.WriteLine(sv);
}

void TimKiemTheoHoTen()
{
    Console.Write("\nNhập tên cần tìm: ");
    string tuKhoa = Console.ReadLine();

    var ketQua = danhSach.Where(x =>
        x.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase));
    XuatDanhSach(ketQua);
}

void LocTheoKhoa()
{
    Console.Write("\nNhập khóa cần lọc: ");
    string khoa = Console.ReadLine();
    var ketQua = danhSach.Where(x =>
        x.Khoa.Equals(khoa, StringComparison.OrdinalIgnoreCase));

    XuatDanhSach(ketQua);
}

void SapXepTheoDiemTB()
{
    var ketQua = danhSach.OrderByDescending(x => x.DiemTB);
    XuatDanhSach(ketQua);
}

void ThongKeTheoKhoa()
{
    Console.WriteLine("\n--- THỐNG KÊ THEO KHOA ---");

    if (!danhSach.Any())
    {
        Console.WriteLine("(Không có dữ liệu)\n");
        return;
    }

    var thongKe = danhSach
        .GroupBy(x => x.Khoa)
        .Select(g => new
        {
            Khoa = g.Key,
            SoLuong = g.Count(),
            DiemTrungBinh = g.Average(x => x.DiemTB)
        })
        .OrderByDescending(x => x.SoLuong);

    foreach (var nhom in thongKe)
    {
        Console.WriteLine("Khoa: {0,-15} | So luong: {1,3} | Diem TB: { 2:0.00}", nhom.Khoa, nhom.SoLuong, nhom.DiemTrungBinh); 
    } 
} 
 
double NhapSoThuc(string thongBao, double min, double max)
{
    double gtri;
    while (true)
    {
        Console.Write(thongBao);
        if (double.TryParse(Console.ReadLine(), out gtri) && gtri >= min &&
gtri <= max)
            return gtri;
        Console.WriteLine("=> Giá trị không hợp lệ, nhập lại (từ " + min + " đến " + max + ").");
    }
}