struct LienHe
{
    public string ten;
    public string sdt;
}
struct SV
{
    public int MaSV;
    public string Ten;
    public float DiemTB;
}
class NodeSV
{
    public SV sv;
    public NodeSV left;
    public NodeSV right;
}
class Program
{
    static void Bai1C8()
    {
        List<LienHe> dslh = new List<LienHe>();
        bool daSapXep = false;

        string NhapTrong(string st)
        {
            string s;
            do
            {
                Console.Write(st);
                s = Console.ReadLine();
            } while (string.IsNullOrEmpty(s));
            return s;
        }

        string Nhapsdt(string st)
        {
            string s;
            bool hopLe;
            do
            {
                Console.Write(st);
                s = Console.ReadLine();
                hopLe = !string.IsNullOrEmpty(s) && s.Length >= 9 && s.Length <= 11;
                if (hopLe)
                {
                    foreach (char c in s)
                        if (!char.IsDigit(c)) { hopLe = false; break; }
                }
                if (!hopLe)
                    Console.WriteLine("Số điện thoại gồm 9 đến 11 chữ số!");
            } while (!hopLe);
            return s;
        }

        string LayTen(string hoten)
        {
            hoten = hoten.Trim();
            int vt = hoten.LastIndexOf(' ');
            return hoten.Substring(vt + 1);
        }

        void Nhap()
        {
            LienHe lh = new LienHe();

            lh.ten = NhapTrong("Nhập họ tên: ");
            lh.sdt = Nhapsdt("Nhập số điện thoại: ");

            foreach (var item in dslh)
            {
                if (item.sdt == lh.sdt)
                {
                    Console.WriteLine("Số điện thoại đã tồn tại!");
                    return;
                }
            }
            dslh.Add(lh);
            daSapXep = false; 
            Console.WriteLine("Đã thêm liên hệ!");
        }

        void Xoa()
        {
            string key = NhapTrong("Nhập số điện thoại muốn xóa: ");
            for (int i = 0; i < dslh.Count; i++)
            {
                if (dslh[i].sdt == key)
                {
                    dslh.RemoveAt(i);
                    Console.WriteLine("Đã xóa số khỏi danh bạ!");
                    return;
                }
            }
            Console.WriteLine("Số điện thoại không tồn tại!");
        }

        void HienThi()
        {
            if (dslh.Count == 0)
            {
                Console.WriteLine("Danh sách liên hệ đang trống");
                return;
            }
            Console.WriteLine("== Danh sách liên hệ ==");
            Console.WriteLine("{0,-20} {1,-10}", "Họ tên", "Số ĐT");
            foreach (var lh in dslh)
                Console.WriteLine($"{lh.ten,-20} {lh.sdt,-10}");
        }

        void LinearSearchSDT(string st)
        {
            bool tontai = false;
            foreach (var lh in dslh)
            {
                if (lh.sdt.Contains(st))
                {
                    if (!tontai)
                        Console.WriteLine("{0,-20} {1,-10}", "Họ tên", "Số ĐT");
                    Console.WriteLine($"{lh.ten,-20} {lh.sdt,-10}");
                    tontai = true;
                }
            }
            if (!tontai)
                Console.WriteLine("Danh bạ không có liên hệ nào trùng khớp!");
        }

        void LinearSearchTEN(string st)
        {
            bool tontai = false;
            foreach (var lh in dslh)
            {
                if (lh.ten.ToLower().Contains(st.ToLower()))
                {
                    if (!tontai)
                        Console.WriteLine("{0,-20} {1,-10}", "Họ tên", "Số ĐT");
                    Console.WriteLine($"{lh.ten,-20} {lh.sdt,-10}");
                    tontai = true;
                }
            }
            if (!tontai)
                Console.WriteLine("Danh bạ không có liên hệ nào trùng khớp!");
        }

        int SoSanh(string a, string b)
        {
            int c = LayTen(a).CompareTo(LayTen(b));
            if (c == 0)
                c = a.CompareTo(b);
            return c;
        }

        void SelectionSortTEN()
        {
            for (int i = 0; i < dslh.Count - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < dslh.Count; j++)
                {
                    if (SoSanh(dslh[j].ten, dslh[min].ten) < 0)
                        min = j;
                }
                if (min != i)
                {
                    LienHe tmp = dslh[i];
                    dslh[i] = dslh[min];
                    dslh[min] = tmp;
                }
            }
            daSapXep = true;
        }

        void BinarySearchTEN(string target)
        {
            int left = 0;
            int right = dslh.Count - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int c = SoSanh(dslh[mid].ten, target);

                if (c == 0)
                {
                    Console.WriteLine("{0,-20} {1,-10}", "Họ tên", "Số ĐT");
                    Console.WriteLine($"{dslh[mid].ten,-20} {dslh[mid].sdt,-10}");
                    return;
                }
                if (c < 0)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            Console.WriteLine("Không tìm thấy!");
        }

        int chon;
        do
        {
            Console.WriteLine("\n===== QUẢN LÝ DANH BẠ =====");
            Console.WriteLine("1. Nhập thêm liên hệ");
            Console.WriteLine("2. Hiển thị danh sách");
            Console.WriteLine("3. Tìm tuần tự theo số điện thoại");
            Console.WriteLine("4. Tìm tuần tự theo tên");
            Console.WriteLine("5. Sắp xếp theo tên");
            Console.WriteLine("6. Tìm nhị phân theo tên");
            Console.WriteLine("7. Xóa liên hệ");
            Console.WriteLine("0. Thoát");
            do
            {
                Console.Write("Chọn: ");
            } while (!int.TryParse(Console.ReadLine(), out chon));

            switch (chon)
            {
                case 1:
                    Nhap();
                    break;
                case 2:
                    HienThi();
                    break;
                case 3:
                    LinearSearchSDT(NhapTrong("Nhập số điện thoại cần tìm: "));
                    break;
                case 4:
                    LinearSearchTEN(NhapTrong("Nhập tên cần tìm: "));
                    break;
                case 5:
                    SelectionSortTEN();
                    Console.WriteLine("Đã sắp xếp theo tên.");
                    HienThi();
                    break;
                case 6:
                    if (!daSapXep)
                    {
                        Console.WriteLine("Danh bạ chưa sắp xếp theo tên! Hãy chọn mục 5 trước.");
                        break;
                    }
                    BinarySearchTEN(NhapTrong("Nhập họ tên đầy đủ cần tìm: "));
                    break;
                case 7:
                    Xoa();
                    break;
            }
        } while (chon != 0);
    }
    static void Bai2C8()
    {
        NodeSV root = null;

        string NhapTrong(string st)
        {
            string s;
            do
            {
                Console.Write(st);
                s = Console.ReadLine();
            } while (string.IsNullOrEmpty(s));
            return s;
        }

        int NhapSo(string st)
        {
            int v;
            do
            {
                Console.Write(st);
            } while (!int.TryParse(Console.ReadLine(), out v));
            return v;
        }

        float NhapDiem(string st)
        {
            float d;
            do
            {
                Console.Write(st);
            } while (!float.TryParse(Console.ReadLine(), out d) || d < 0 || d > 10);
            return d;
        }

        NodeSV Them(NodeSV node, SV sv)
        {
            if (node == null)
            {
                NodeSV moi = new NodeSV();
                moi.sv = sv;
                return moi;
            }
            if (sv.MaSV < node.sv.MaSV)
                node.left = Them(node.left, sv);
            else if (sv.MaSV > node.sv.MaSV)
                node.right = Them(node.right, sv);
            return node;
        }

        NodeSV TimKiem(NodeSV node, int ma)
        {
            if (node == null)
                return null;
            if (ma == node.sv.MaSV)
                return node;
            if (ma < node.sv.MaSV)
                return TimKiem(node.left, ma);
            return TimKiem(node.right, ma);
        }

        NodeSV TimMin(NodeSV node)
        {
            while (node.left != null)
                node = node.left;
            return node;
        }

        NodeSV Xoa(NodeSV node, int ma)
        {
            if (node == null)
                return null;

            if (ma < node.sv.MaSV)
                node.left = Xoa(node.left, ma);
            else if (ma > node.sv.MaSV)
                node.right = Xoa(node.right, ma);
            else
            {
                if (node.left == null)
                    return node.right;
                if (node.right == null)
                    return node.left;

                NodeSV min = TimMin(node.right);
                node.sv = min.sv;
                node.right = Xoa(node.right, min.sv.MaSV);
            }
            return node;
        }

        void LNR(NodeSV node)
        {
            if (node == null)
                return;
            LNR(node.left);
            Console.WriteLine($"{node.sv.MaSV,-10} {node.sv.Ten,-20} {node.sv.DiemTB,-6:F2}");
            LNR(node.right);
        }

        bool LaBST(NodeSV node, long min, long max)
        {
            if (node == null)
                return true;
            if (node.sv.MaSV <= min || node.sv.MaSV >= max)
                return false;
            return LaBST(node.left, min, node.sv.MaSV) && LaBST(node.right, node.sv.MaSV, max);
        }

        void KiemTra()
        {
            if (LaBST(root, long.MinValue, long.MaxValue))
                Console.WriteLine("(Cây vẫn giữ tính chất BST)");
            else
                Console.WriteLine("(Cây KHÔNG còn là BST!)");
        }

        void ThemSV()
        {
            SV sv = new SV();
            sv.MaSV = NhapSo("Nhập mã sinh viên: ");
            if (TimKiem(root, sv.MaSV) != null)
            {
                Console.WriteLine("Mã sinh viên đã tồn tại!");
                return;
            }
            sv.Ten = NhapTrong("Nhập họ tên: ");
            sv.DiemTB = NhapDiem("Nhập điểm trung bình (0-10): ");
            root = Them(root, sv);
            Console.WriteLine("Đã thêm sinh viên!");
            KiemTra();
        }

        void TimSV()
        {
            int ma = NhapSo("Nhập mã sinh viên cần tìm: ");
            NodeSV kq = TimKiem(root, ma);
            if (kq == null)
            {
                Console.WriteLine("Không tìm thấy sinh viên có mã " + ma + "!");
                return;
            }
            Console.WriteLine("{0,-10} {1,-20} {2,-6}", "Mã SV", "Họ tên", "ĐTB");
            Console.WriteLine($"{kq.sv.MaSV,-10} {kq.sv.Ten,-20} {kq.sv.DiemTB,-6:F2}");
        }

        void XoaSV()
        {
            int ma = NhapSo("Nhập mã sinh viên cần xóa: ");
            if (TimKiem(root, ma) == null)
            {
                Console.WriteLine("Mã sinh viên không tồn tại!");
                return;
            }
            root = Xoa(root, ma);
            Console.WriteLine("Đã xóa sinh viên!");
            KiemTra();
        }

        void HienThi()
        {
            if (root == null)
            {
                Console.WriteLine("Danh sách trống!");
                return;
            }
            Console.WriteLine("== Danh sách sinh viên (mã tăng dần) ==");
            Console.WriteLine("{0,-10} {1,-20} {2,-6}", "Mã SV", "Họ tên", "ĐTB");
            LNR(root);
        }

        int chon;
        do
        {
            Console.WriteLine("\n===== QUẢN LÝ SINH VIÊN (BST) =====");
            Console.WriteLine("1. Thêm sinh viên");
            Console.WriteLine("2. Tìm kiếm sinh viên theo mã");
            Console.WriteLine("3. Xóa sinh viên theo mã");
            Console.WriteLine("4. Hiển thị danh sách (mã tăng dần)");
            Console.WriteLine("0. Thoát");
            chon = NhapSo("Chọn: ");

            switch (chon)
            {
                case 1:
                    ThemSV();
                    break;
                case 2:
                    TimSV();
                    break;
                case 3:
                    XoaSV();
                    break;
                case 4:
                    HienThi();
                    break;
            }
        } while (chon != 0);
    }
    static void BaiBS5()
    {
        int n;
        do
        {
            Console.Write("Nhập số lượng phần tử của dãy: ");
        } while (!int.TryParse(Console.ReadLine(), out n) || n <= 0);

        int[] arr = new int[n];
        for (int i = 0; i < n; i++)
        {
            int v;
            do
            {
                Console.Write($"Nhập phần tử thứ {i + 1}: ");
            } while (!int.TryParse(Console.ReadLine(), out v));
            arr[i] = v;
        }

        int NhapX()
        {
            int giatri;
            do
            {
                Console.Write("Nhập giá trị X cần tìm: ");
            } while (!int.TryParse(Console.ReadLine(), out giatri));
            return giatri;
        }

        void HienThi(string st)
        {
            Console.Write($"Dãy {st}: ");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
        }

        int LinearSearch(int[] a, int k)
        {
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] == k)
                    return i;
            }
            return -1;
        }

        int BinarySearch(int[] a, int k)
        {
            int left = 0;
            int right = a.Length - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                if (a[mid] == k)
                    return mid;
                if (a[mid] < k)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return -1;
        }

        bool DaSapXep(int[] a)
        {
            for (int i = 1; i < a.Length; i++)
            {
                if (a[i - 1] > a[i])
                    return false;
            }
            return true;
        }

        void SelectionSort()
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[min])
                        min = j;
                }
                if (min != i)
                {
                    int tmp = arr[i];
                    arr[i] = arr[min];
                    arr[min] = tmp;
                }
            }
        }

        void TimTuyenTinh()
        {
            int x = NhapX();
            int vt = LinearSearch(arr, x);
            if (vt == -1)
                Console.WriteLine($"Không tìm thấy {x} trong dãy!");
            else
                Console.WriteLine($"Tìm thấy {x} tại vị trí {vt} (chỉ số tính từ 0)");
        }

        void TimNhiPhan()
        {
            if (!DaSapXep(arr))
            {
                Console.WriteLine("Dãy chưa được sắp xếp tăng dần, không thể tìm nhị phân! (chọn 3 để sắp xếp)");
                return;
            }
            int x = NhapX();
            int vt = BinarySearch(arr, x);
            if (vt == -1)
                Console.WriteLine($"Không tìm thấy {x} trong dãy!");
            else
                Console.WriteLine($"Tìm thấy {x} tại vị trí {vt} (chỉ số tính từ 0)");
        }

        int chon;
        do
        {
            Console.WriteLine("\n===== TÌM KIẾM TRONG DÃY SỐ =====");
            Console.WriteLine("1. Hiển thị dãy");
            Console.WriteLine("2. Tìm tuyến tính (Linear Search)");
            Console.WriteLine("3. Sắp xếp dãy tăng dần");
            Console.WriteLine("4. Tìm nhị phân (Binary Search)");
            Console.WriteLine("0. Thoát");
            do
            {
                Console.Write("Chọn: ");
            } while (!int.TryParse(Console.ReadLine(), out chon));

            switch (chon)
            {
                case 1:
                    HienThi("hiện tại");
                    break;
                case 2:
                    TimTuyenTinh();
                    break;
                case 3:
                    SelectionSort();
                    HienThi("sau khi sắp xếp");
                    break;
                case 4:
                    TimNhiPhan();
                    break;
            }
        } while (chon != 0);
    }
    static void BaiBS6()
    {
        List<SV> dssv = new List<SV>();
        NodeSV root = null;

        string NhapTrong(string st)
        {
            string s;
            do
            {
                Console.Write(st);
                s = Console.ReadLine();
            } while (string.IsNullOrEmpty(s));
            return s;
        }

        int NhapSo(string st)
        {
            int v;
            do
            {
                Console.Write(st);
            } while (!int.TryParse(Console.ReadLine(), out v));
            return v;
        }

        float NhapDiem(string st)
        {
            float d;
            do
            {
                Console.Write(st);
            } while (!float.TryParse(Console.ReadLine(), out d) || d < 0 || d > 10);
            return d;
        }

        NodeSV Them(NodeSV node, SV sv)
        {
            if (node == null)
            {
                NodeSV moi = new NodeSV();
                moi.sv = sv;
                return moi;
            }
            if (sv.MaSV < node.sv.MaSV)
                node.left = Them(node.left, sv);
            else if (sv.MaSV > node.sv.MaSV)
                node.right = Them(node.right, sv);
            return node;
        }

        void LNR(NodeSV node)
        {
            if (node == null)
                return;
            LNR(node.left);
            Console.WriteLine($"{node.sv.MaSV,-10} {node.sv.Ten,-20} {node.sv.DiemTB,-6:F2}");
            LNR(node.right);
        }

        void NhapSV()
        {
            SV sv = new SV();
            bool trung;
            do
            {
                sv.MaSV = NhapSo("Nhập mã sinh viên: ");
                trung = false;
                foreach (var item in dssv)
                {
                    if (item.MaSV == sv.MaSV)
                    {
                        Console.WriteLine("Mã sinh viên đã tồn tại!");
                        trung = true;
                        break;
                    }
                }
            } while (trung);
            sv.Ten = NhapTrong("Nhập họ tên: ");
            sv.DiemTB = NhapDiem("Nhập điểm trung bình (0-10): ");
            dssv.Add(sv);
            root = null;
            Console.WriteLine("Đã thêm sinh viên! (cần xây dựng lại cây BST ở mục 4)");
        }

        void HienThiDS()
        {
            if (dssv.Count == 0)
            {
                Console.WriteLine("Danh sách trống!");
                return;
            }
            Console.WriteLine("== Danh sách sinh viên ==");
            Console.WriteLine("{0,-10} {1,-20} {2,-6}", "Mã SV", "Họ tên", "ĐTB");
            foreach (var sv in dssv)
                Console.WriteLine($"{sv.MaSV,-10} {sv.Ten,-20} {sv.DiemTB,-6:F2}");
        }

        void InDiemTren7()
        {
            bool coKetQua = false;
            foreach (var sv in dssv)
            {
                if (sv.DiemTB > 7)
                {
                    if (!coKetQua)
                    {
                        Console.WriteLine("== Sinh viên có điểm trung bình > 7 ==");
                        Console.WriteLine("{0,-10} {1,-20} {2,-6}", "Mã SV", "Họ tên", "ĐTB");
                    }
                    Console.WriteLine($"{sv.MaSV,-10} {sv.Ten,-20} {sv.DiemTB,-6:F2}");
                    coKetQua = true;
                }
            }
            if (!coKetQua)
                Console.WriteLine("Không có sinh viên nào có điểm trung bình > 7!");
        }

        void XayDungCay()
        {
            if (dssv.Count == 0)
            {
                Console.WriteLine("Danh sách trống, không có gì để xây dựng cây!");
                return;
            }
            root = null;
            foreach (var sv in dssv)
                root = Them(root, sv);
            Console.WriteLine("Đã xây dựng cây BST từ " + dssv.Count + " sinh viên.");
        }

        void HienThiCay()
        {
            if (root == null)
            {
                Console.WriteLine("Cây chưa được xây dựng hoặc đang rỗng!");
                return;
            }
            Console.WriteLine("== Duyệt cây LNR (mã tăng dần) ==");
            Console.WriteLine("{0,-10} {1,-20} {2,-6}", "Mã SV", "Họ tên", "ĐTB");
            LNR(root);
        }

        void TimTrongCay()
        {
            if (root == null)
            {
                Console.WriteLine("Cây chưa được xây dựng! Hãy chọn mục 4 trước.");
                return;
            }
            int ma = NhapSo("Nhập mã sinh viên cần tìm: ");
            NodeSV p = root;
            int soLanSoSanh = 0;
            while (p != null)
            {
                soLanSoSanh++;
                if (ma == p.sv.MaSV)
                    break;
                if (ma < p.sv.MaSV)
                    p = p.left;
                else
                    p = p.right;
            }
            if (p == null)
            {
                Console.WriteLine($"Không tìm thấy sinh viên có mã {ma}! (đã so sánh {soLanSoSanh} lần)");
            }
            else
            {
                Console.WriteLine("{0,-10} {1,-20} {2,-6}", "Mã SV", "Họ tên", "ĐTB");
                Console.WriteLine($"{p.sv.MaSV,-10} {p.sv.Ten,-20} {p.sv.DiemTB,-6:F2}");
                Console.WriteLine($"(đã so sánh {soLanSoSanh} lần)");
            }
        }

        int chon;
        do
        {
            Console.WriteLine("\n===== QUẢN LÝ SINH VIÊN (TÌM KIẾM + BST) =====");
            Console.WriteLine("1. Nhập thêm sinh viên vào danh sách");
            Console.WriteLine("2. Hiển thị danh sách");
            Console.WriteLine("3. In sinh viên có điểm trung bình > 7");
            Console.WriteLine("4. Xây dựng cây BST theo mã sinh viên");
            Console.WriteLine("5. Hiển thị cây (LNR)");
            Console.WriteLine("6. Tìm nhanh sinh viên theo mã trong cây");
            Console.WriteLine("0. Thoát");
            chon = NhapSo("Chọn: ");

            switch (chon)
            {
                case 1:
                    NhapSV();
                    break;
                case 2:
                    HienThiDS();
                    break;
                case 3:
                    InDiemTren7();
                    break;
                case 4:
                    XayDungCay();
                    break;
                case 5:
                    HienThiCay();
                    break;
                case 6:
                    TimTrongCay();
                    break;
            }
        } while (chon != 0);
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.Unicode;
        Console.InputEncoding = System.Text.Encoding.Unicode;

        Console.WriteLine("=== Bài 1 Chương 8 ===");
        Bai1C8();
        Console.WriteLine("=== Bài 2 Chương 8 ===");
        Bai2C8();
        Console.WriteLine("=== Bài bổ sung 5 ===");
        BaiBS5();
        Console.WriteLine("=== Bài bổ sung 6 ===");
        BaiBS6();
    }
}