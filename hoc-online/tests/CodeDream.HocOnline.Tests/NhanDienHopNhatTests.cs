using CodeDream.HocOnline.NhanDien;

namespace CodeDream.HocOnline.Tests;

/// <summary>(v4) Hợp nhất tín hiệu AI (mục 27, 32.2): trạng thái, dòng thời gian, cảnh báo — lớp thuần, không sidecar.</summary>
public sealed class NhanDienHopNhatTests
{
    const string D = "hv-30000000000000000000000000000001";
    static readonly DateTimeOffset Luc = new(2026, 11, 25, 14, 0, 0, TimeSpan.Zero);

    readonly GioCoDinh _gio = new(Luc);
    readonly NhanDienOptions _o = new();
    readonly TrangThaiAiLop _lop = new();
    readonly HopNhatAi _h;

    public NhanDienHopNhatTests() => _h = new HopNhatAi(_o, _gio);

    static NguCanhAi Nc(bool lamGame = false, bool trongPhong = true, DateTimeOffset? giamSatTu = null) =>
        new(lamGame, trongPhong ? new HashSet<string> { D } : [], giamSatTu);

    /// <summary>(v6) Mẫu màn hình do trình duyệt tự phân loại: xác suất cao nhất là nhãn.</summary>
    internal static MauManHinh Mau(string nhan, double dtc = 0.95, bool tabAn = false, double chuKy = 30, string luat = "clip",
        string bac = BacAi.DayDu, params string[] tuKhoa) =>
        new("0123456789abcdef", tabAn, bac, null, chuKy, nhan, dtc, luat,
            NhanAi.TatCa.ToDictionary(n => n, n => n == nhan ? dtc : (1 - dtc) / 6), tuKhoa, false, null, "mobileclip-s0-fp16");

    internal static MauManHinh MauTat(string lyDo = "may-yeu", bool tabAn = false, double chuKy = 60) =>
        new("0123456789abcdef", tabAn, BacAi.Tat, lyDo, chuKy, null, null, null, null, [], false, null, null);

    HocVienAi Hv => _lop.HocVien[D];
    void Toi(double giay) => _gio.Luc = _gio.Luc.AddSeconds(giay);

    List<CanhBaoMoi> ManHinh(string nhan, double dtc = 0.95, NguCanhAi? nc = null, bool? tab = null, params string[] tk) =>
        _h.NhanManHinh(_lop, D, "Bé An", Mau(nhan, dtc, tabAn: tab ?? _lop.HocVien.GetValueOrDefault(D)?.TabAn ?? false, tuKhoa: tk), nc ?? Nc());

    /// <summary>Cửa sổ cam 12 s: mọi mẫu có / không cờ.</summary>
    List<CanhBaoMoi> Cam(int soMau = 5, int coMat = 5, int nhinNgoai = 0, int nhamMat = 0, int soMauDt = 0, int dt = 0, string? tat = null,
        NguCanhAi? nc = null)
    {
        var den = _gio.Luc;
        return _h.NhanCam(_lop, D, "Bé An", new TinHieuCam(den.AddSeconds(-12), den, soMau, coMat, 0, nhinNgoai, nhamMat, soMauDt, dt, 40, tat),
            nc ?? Nc());
    }

    [Fact]
    public void Thu_tu_uu_tien_trang_thai()
    {
        ManHinh("code");
        Assert.Equal(TrangThaiAi.Hoc, Hv.TrangThai);
        ManHinh("khac");
        Assert.Equal(TrangThaiAi.KhongRo, Hv.TrangThai);
        ManHinh("game");
        Assert.Equal(TrangThaiAi.Choi, Hv.TrangThai);
        // Không ở phòng nào của lớp → vắng mặt, dù màn hình đang chơi.
        _h.TinhLai(_lop, Nc(trongPhong: false));
        Assert.Equal(TrangThaiAi.VangMat, Hv.TrangThai);
        // Camera không thấy mặt liên tục ≥ 60 s → vắng mặt, đứng trên "chơi".
        Toi(10); ManHinh("game");
        Cam(coMat: 0); Toi(12); Cam(coMat: 0); Toi(12); Cam(coMat: 0); Toi(12); Cam(coMat: 0);   // mốc = đầu cửa sổ đầu
        Assert.Equal(TrangThaiAi.Choi, Hv.TrangThai);                     // 48 s chưa đủ
        Toi(12); Cam(coMat: 0);
        Assert.Equal(TrangThaiAi.VangMat, Hv.TrangThai);                   // 60 s
    }

    [Fact]
    public void Hoc_can_camera_khong_bao_nhin_ngoai_lau_hay_dien_thoai()
    {
        ManHinh("tai-lieu");
        Cam(soMauDt: 2, dt: 1);
        Assert.Equal(TrangThaiAi.KhongRo, Hv.TrangThai);                   // màn hình học nhưng có điện thoại
        Toi(5); Cam(soMauDt: 2, dt: 0);
        Assert.Equal(TrangThaiAi.Hoc, Hv.TrangThai);
        _o.NhinNgoaiGiay = 12;
        Toi(5); Cam(soMau: 5, nhinNgoai: 5);                                 // một cửa sổ 12 s nhìn ngoài
        Assert.Equal(TrangThaiAi.KhongRo, Hv.TrangThai);
        Toi(5); Cam(soMau: 5, nhinNgoai: 1);
        Assert.Equal(TrangThaiAi.Hoc, Hv.TrangThai);
    }

    [Fact]
    public void Lam_game_khong_bao_tro_choi_video_van_bao()
    {
        var nc = Nc(lamGame: true);
        Assert.Empty(ManHinh("game", nc: nc));
        Toi(30);
        Assert.Empty(ManHinh("game", nc: nc));
        Assert.Equal(TrangThaiAi.Hoc, Hv.TrangThai);
        Toi(30); Assert.Empty(ManHinh("video", nc: nc));
        Toi(30);
        var cb = Assert.Single(ManHinh("video", nc: nc, tk: "youtube"));
        Assert.Equal(LoaiCanhBao.ManHinhChoi, cb.Loai);
        Assert.Equal("video", cb.Nhan);
        Assert.Equal(TrangThaiAi.Choi, Hv.TrangThai);
    }

    [Fact]
    public void Duoi_nguong_choi_khong_tinh()
    {
        ManHinh("game", 0.59);
        Assert.Equal(TrangThaiAi.KhongRo, Hv.TrangThai);
        Toi(30); Assert.Empty(ManHinh("game", 0.59));
        Toi(30); Assert.Empty(ManHinh("game", 0.6));
        Assert.Equal(TrangThaiAi.Choi, Hv.TrangThai);
    }

    [Fact]
    public void Hai_anh_choi_lien_tiep_mot_canh_bao_xen_anh_hoc_thi_khong()
    {
        Assert.Empty(ManHinh("game"));
        Toi(30); Assert.Empty(ManHinh("code"));
        Toi(30); Assert.Empty(ManHinh("mang-xa-hoi"));
        Toi(30);
        var cb = Assert.Single(ManHinh("game", tk: ["roblox", "minecraft", "steam"]));   // khác nhãn vẫn tính liên tiếp (cùng nhóm chơi)
        Assert.Equal("Màn hình: trò chơi (roblox, minecraft) — 2 lần liên tiếp, khoảng 1 phút", cb.LyDo);
        Assert.Equal("mobileclip-s0-fp16", cb.MoHinh);
        Assert.Equal(0.95, cb.DoTinCay);
        Toi(30); Assert.Empty(ManHinh("game"));                            // vẫn chơi, trong 5 phút: không báo lại
    }

    [Fact]
    public void Mau_tat_khong_cat_chuoi_lien_tiep_nhung_van_la_tin_hieu()
    {
        ManHinh("game");
        Toi(30);
        Assert.Empty(_h.NhanManHinh(_lop, D, "Bé An", MauTat("loi"), Nc()));
        Assert.Equal(_gio.Luc, Hv.TinHieuCuoi);
        Assert.Null(Hv.Nhan);                                                // không có nhãn: màn hình không quyết định trạng thái
        Assert.Equal(TrangThaiAi.KhongRo, Hv.TrangThai);
        Assert.Equal(new MayManHinhDto("tat", "loi", 60), HopNhatAi.May(Hv).ManHinh);
        Assert.Null(HopNhatAi.Dong(Hv).ManHinh);
        Toi(30);
        Assert.Single(ManHinh("video"));
    }

    [Fact]
    public void Chan_lap_theo_ChanLapPhut()
    {
        ManHinh("game"); Toi(30);
        Assert.Single(ManHinh("game"));
        for (var i = 0; i < 9; i++) { Toi(30); Assert.Empty(ManHinh("game")); }   // 4,5 phút
        Toi(30);
        Assert.Single(ManHinh("game"));                                      // 5 phút sau lần báo trước
        // Điều kiện hết rồi xuất hiện lại trong 5 phút: vẫn không báo.
        Toi(30); ManHinh("code"); Toi(30); ManHinh("game"); Toi(30);
        Assert.Empty(ManHinh("game"));
    }

    [Fact]
    public void Noi_cua_so_cam_dat_khong_dat_va_it_mau()
    {
        Cam(coMat: 0);                                                       // mốc = đầu cửa sổ (−12 s)
        var moc = Hv.KhongMatTu;
        Assert.Equal(_gio.Luc.AddSeconds(-12), moc);
        Toi(12); Cam(soMau: 1, coMat: 1);                                    // soMau < 2: giữ nguyên
        Assert.Equal(moc, Hv.KhongMatTu);
        Toi(12); Cam(soMau: 5, coMat: 1);                                    // 4/5 = 0,8 không mặt: đạt
        Assert.Equal(moc, Hv.KhongMatTu);
        Toi(12); Cam(soMau: 5, coMat: 2);                                    // 3/5: không đạt → xoá
        Assert.Null(Hv.KhongMatTu);
    }

    [Fact]
    public void Khong_thay_mat_60_giay_bao_kem_anh_gan_nhat()
    {
        ManHinh("code");
        Toi(20);
        List<CanhBaoMoi> cb = [];
        cb.AddRange(Cam(coMat: 0));
        for (var i = 0; i < 3; i++) { Toi(12); cb.AddRange(Cam(coMat: 0)); }
        Assert.Empty(cb);                                                    // 60 − 12 = 48 s
        Toi(12);
        var c = Assert.Single(Cam(coMat: 0));
        Assert.Equal(LoaiCanhBao.KhongThayMat, c.Loai);
        Assert.Equal("Không thấy mặt trước camera 1 phút", c.LyDo);
        Assert.Null(c.Nhan);
    }

    [Fact]
    public void Nhin_ngoai_va_nham_mat()
    {
        _o.NhinNgoaiGiay = 6; _o.NhamMatGiay = 6;
        Assert.Equal([LoaiCanhBao.NhinNgoai], Cam(soMau: 3, coMat: 3, nhinNgoai: 3).Select(c => c.Loai));   // cửa sổ 12 s ≥ 6 s
        Toi(3);
        Assert.Equal([LoaiCanhBao.NhamMat], Cam(soMau: 3, coMat: 3, nhinNgoai: 3, nhamMat: 3).Select(c => c.Loai));
        Toi(12);
        Assert.Empty(Cam(soMau: 3, coMat: 3, nhinNgoai: 3, nhamMat: 3));    // chặn lặp
        Assert.Equal(TrangThaiAi.KhongRo, Hv.TrangThai);
    }

    [Fact]
    public void Tat_camera_bo_moi_luat_camera()
    {
        Cam(coMat: 0);
        for (var i = 0; i < 3; i++) { Toi(12); Cam(coMat: 0); }
        Toi(12);
        Assert.Empty(Cam(soMau: 0, coMat: 0, tat: "cham"));                  // đủ 60 s nhưng camera đã tắt phân tích
        Assert.Null(Hv.KhongMatTu);
        Toi(12);
        Assert.Empty(Cam(soMau: 0, coMat: 0, soMauDt: 0, dt: 0, tat: "cham"));
        Assert.Equal("cham", Hv.Cam!.Tat);
        _h.TinhLai(_lop, Nc());
        Assert.NotEqual(TrangThaiAi.VangMat, Hv.TrangThai);
    }

    [Fact]
    public void Dien_thoai_3_lan_trong_120_giay()
    {
        Assert.Empty(Cam(soMauDt: 2, dt: 1));
        Toi(100);
        Assert.Empty(Cam(soMauDt: 2, dt: 1));
        Toi(30);                                                             // lần đầu đã ra khỏi cửa sổ 120 s
        Assert.Empty(Cam(soMauDt: 2, dt: 1));
        Toi(12);
        var c = Assert.Single(Cam(soMauDt: 2, dt: 1));
        Assert.Equal(LoaiCanhBao.DienThoai, c.Loai);
        Assert.Equal("Có điện thoại trong tay (3 lần trong 2 phút)", c.LyDo);
    }

    [Fact]
    public void Tab_an_chi_bao_khi_man_hinh_khong_phai_hoc_va_ai_man_hinh_khong_tat()
    {
        // Màn hình học: không báo.
        ManHinh("code");
        _h.NhanTab(_lop, D, "Bé An", true, Nc());
        Toi(30); ManHinh("code"); Toi(31);
        Assert.Empty(_h.TinhLai(_lop, Nc()));
        // Mẫu gần nhất bậc "tat" (máy yếu, AI màn hình tắt): không báo tab-an — làm bài ở cửa sổ khác là bình thường.
        _h.NhanManHinh(_lop, D, "Bé An", MauTat(tabAn: true), Nc());
        Toi(61);
        Assert.Empty(_h.TinhLai(_lop, Nc()));
        var c = Assert.Single(ManHinh("khac"));
        Assert.Equal(LoaiCanhBao.TabAn, c.Loai);
        Assert.Equal("Rời trang lớp học hơn 1 phút, màn hình: khác", c.LyDo);
        // Hiện lại: xoá mốc.
        _h.NhanTab(_lop, D, null, false, Nc());
        Assert.Null(Hv.TabAnTu);
    }

    [Fact]
    public void Tab_an_khong_co_anh_hieu_luc_van_tinh()
    {
        Cam();
        _h.NhanTab(_lop, D, "Bé An", true, Nc());
        Toi(60);
        var c = Assert.Single(_h.TinhLai(_lop, Nc()));
        Assert.EndsWith("màn hình: chưa có kết quả AI", c.LyDo);
    }

    [Fact]
    public void Tab_qua_tham_so_man_hinh()
    {
        ManHinh("khac", tab: true);
        Assert.True(Hv.TabAn);
        Toi(30); ManHinh("khac", tab: true);
        Toi(30);
        Assert.Single(ManHinh("khac", tab: true), c => c.Loai == LoaiCanhBao.TabAn);
    }

    [Fact]
    public void Mat_tin_hieu_90_giay_thanh_vang_mat_va_khong_bao()
    {
        ManHinh("game"); Toi(30); ManHinh("game");
        _h.NhanTab(_lop, D, null, true, Nc());
        Toi(89);
        _h.TinhLai(_lop, Nc());
        Assert.NotEqual(TrangThaiAi.VangMat, Hv.TrangThai);
        Toi(2);
        Assert.Empty(_h.TinhLai(_lop, Nc()));                                // tab ẩn > 60 s nhưng không còn tín hiệu
        Assert.Equal(TrangThaiAi.VangMat, Hv.TrangThai);
    }

    [Fact]
    public void Doan_noi_lien_va_cat_500()
    {
        ManHinh("code"); Toi(10);
        _h.TinhLai(_lop, Nc()); Toi(10);
        ManHinh("game");
        Assert.Equal(2, Hv.Doan.Count);
        Assert.Equal((Luc.UtcDateTime, Luc.AddSeconds(20).UtcDateTime, TrangThaiAi.Hoc),
            (Hv.Doan[0].Tu, Hv.Doan[0].Den, Hv.Doan[0].TrangThai));          // đoạn trước kết thúc đúng lúc đoạn sau bắt đầu
        Assert.Equal(Luc.AddSeconds(20).UtcDateTime, Hv.Doan[1].Tu);
        Assert.Equal(Luc.AddSeconds(20), Hv.TrangThaiTu);
        for (var i = 0; i < 600; i++)
        {
            Toi(1);
            ManHinh("game", nc: Nc(lamGame: i % 2 == 0));                   // hoc / choi xen kẽ
        }
        Assert.Equal(HopNhatAi.DoanToiDa, Hv.Doan.Count);
        Assert.Equal(_gio.Luc.UtcDateTime, Hv.Doan[^1].Den);
        var dong = HopNhatAi.Dong(Hv, _gio.Luc.AddSeconds(-10));
        Assert.Equal(12, dong.Doan.Count);                                   // tin "ai": chỉ đoạn kết thúc trong 10 s gần đây
    }

    [Fact]
    public void Dong_cho_nguoi_day()
    {
        ManHinh("game", 0.93123, tk: "roblox");
        Cam(soMau: 4, coMat: 4, soMauDt: 2, dt: 1);
        var d = HopNhatAi.Dong(Hv);
        Assert.Equal(D, d.DanhTinh);
        Assert.Equal(("game", 0.931, Luc.UtcDateTime), (d.ManHinh!.Nhan, d.ManHinh.DoTinCay, d.ManHinh.Luc));
        Assert.Equal(["roblox"], d.ManHinh.TuKhoa);
        Assert.True(d.Cam!.CoMat);
        Assert.True(d.Cam.DienThoai);
        Assert.False(d.Cam.NhinNgoai);
        Assert.Equal(TrangThaiAi.Choi, d.TrangThai);
    }

    [Fact]
    public void Hieu_luc_theo_chu_ky_cua_mau()
    {
        _h.NhanManHinh(_lop, D, "Bé An", Mau("code", chuKy: 60, bac: BacAi.Nhe), Nc());
        Assert.Equal(TrangThaiAi.Hoc, Hv.TrangThai);
        Assert.Equal(BacAi.Nhe, HopNhatAi.Dong(Hv).ManHinh!.Bac);
        Toi(150); Cam();                                                     // 150 s = 2 × 60 + 30: còn hiệu lực
        Assert.Equal(TrangThaiAi.Hoc, Hv.TrangThai);
        Toi(1); Cam();                                                       // 151 s > 2 × 60 + 30
        Assert.Equal(TrangThaiAi.KhongRo, Hv.TrangThai);
        _h.NhanManHinh(_lop, D, "Bé An", Mau("code", chuKy: 30), Nc());
        Toi(91); Cam();                                                      // chu kỳ 30: 91 s > 2 × 30 + 30 đã hết hiệu lực
        Assert.Equal(TrangThaiAi.KhongRo, Hv.TrangThai);
    }

    [Fact]
    public void Chu_ky_10_giay_mau_ke_den_tre_vi_OCR_van_giu_choi()
    {
        // Mẫu kế hẹn 10 s SAU khi mẫu trước xong (chờ ảnh + xử lý + OCR tới ~12 s): khoảng cách thật ~22 s > 2 × 10 vẫn phải giữ "chơi".
        _h.NhanManHinh(_lop, D, "Bé An", Mau("game", chuKy: 10), Nc());
        Assert.Equal(TrangThaiAi.Choi, Hv.TrangThai);
        Toi(22); Cam();
        Assert.Equal(TrangThaiAi.Choi, Hv.TrangThai);
        Toi(29); Cam();                                                      // 51 s > 2 × 10 + 30: mất hiệu lực
        Assert.Equal(TrangThaiAi.KhongRo, Hv.TrangThai);
    }

    [Fact]
    public void Nhe_canh_bao_choi_ghi_thoi_luong_theo_chu_ky_mau()
    {
        Assert.Empty(_h.NhanManHinh(_lop, D, "Bé An", Mau("game", chuKy: 60, bac: BacAi.Nhe), Nc()));
        Toi(60);
        var cb = Assert.Single(_h.NhanManHinh(_lop, D, "Bé An", Mau("game", chuKy: 60, bac: BacAi.Nhe), Nc()));
        Assert.EndsWith("2 lần liên tiếp, khoảng 2 phút", cb.LyDo);
    }

    [Fact]
    public void Kiem_hop_ly_ha_do_tin_cay()
    {
        // Nhãn chơi đủ ngưỡng mà xác suất của nhãn không lớn nhất → 0,5 (< NguongChoi): không tính chơi.
        var la = Mau("game", 0.9) with
        {
            XacSuat = new Dictionary<string, double> { ["code"] = 0.6, ["game"] = 0.3, ["hoc-code"] = 0.02, ["tai-lieu"] = 0.02,
                ["video"] = 0.02, ["mang-xa-hoi"] = 0.02, ["khac"] = 0.02 },
        };
        Assert.Equal(("game", 0.5), _h.KiemHopLy(la));
        Assert.Empty(_h.NhanManHinh(_lop, D, "Bé An", la, Nc())); Toi(30);
        Assert.Empty(_h.NhanManHinh(_lop, D, "Bé An", la, Nc()));
        Assert.Equal(TrangThaiAi.KhongRo, Hv.TrangThai);
        Assert.Equal(0.5, HopNhatAi.Dong(Hv).ManHinh!.DoTinCay);
        // Luật nhận ra màn hình học mà nhãn ngoài nhóm học → khac, 0.
        Assert.Equal(("khac", 0), _h.KiemHopLy(Mau("game", luat: "giao-dien")));
        Assert.Equal(("khac", 0), _h.KiemHopLy(Mau("video", luat: "tu-ma")));
        Assert.Equal(("code", 0.95), _h.KiemHopLy(Mau("code", luat: "thuong-hieu")));
        Assert.Equal(("game", 0.95), _h.KiemHopLy(Mau("game", luat: "tu-khoa")));
    }

    [Fact]
    public void Mat_tin_hieu_man_hinh_khi_trong_phong_lau_khong_co_mau()
    {
        var gs = _gio.Luc;
        _h.NhanTab(_lop, D, "Bé An", false, Nc(giamSatTu: gs));               // có dòng (tab), chưa gửi mẫu màn hình nào
        Toi(119);
        _h.TinhLai(_lop, Nc(giamSatTu: gs));
        Assert.False(Hv.MatTinHieuManHinh);                                  // lớp giám sát chưa đủ 2 phút
        Toi(32);                                                             // 151 s > 2 × 60 + 30
        _h.TinhLai(_lop, Nc(giamSatTu: gs));
        Assert.Equal(new MayManHinhDto("tat", "mat-tin-hieu", null), HopNhatAi.May(Hv).ManHinh);
        _h.NhanManHinh(_lop, D, "Bé An", Mau("code"), Nc(giamSatTu: gs));
        Assert.Equal(new MayManHinhDto("day-du", null, 30), HopNhatAi.May(Hv).ManHinh);
        Toi(90);                                                             // 2 × 30 + 30 = 90: chưa quá
        _h.TinhLai(_lop, Nc(giamSatTu: gs));
        Assert.False(Hv.MatTinHieuManHinh);
        Toi(1);
        _h.TinhLai(_lop, Nc(giamSatTu: gs));
        Assert.True(Hv.MatTinHieuManHinh);
        _h.TinhLai(_lop, Nc(trongPhong: false, giamSatTu: gs));               // không ở phòng: không xét
        Assert.False(Hv.MatTinHieuManHinh);
    }

    [Fact]
    public void Cam_bac_thap_thieu_tin_hieu_va_so_mau_mat()
    {
        _o.NhamMatGiay = 6;
        var den = _gio.Luc;
        // soMauMat = 1 (landmarker chạy 1 lần / cửa sổ): nhắm mắt 1/1 → kéo dài mốc.
        _h.NhanCam(_lop, D, "Bé An", new TinHieuCam(den.AddSeconds(-12), den, 5, 5, 0, 0, 1, 0, 0, 14, null, BacAi.Nhe, 1, []), Nc());
        Assert.NotNull(Hv.NhamMatTu);
        Assert.True(Hv.Cam!.NhamMat);
        Assert.Equal(new MayCamDto("nhe", [], null), HopNhatAi.May(Hv).Cam);
        // toi-thieu: không có nhắm mắt / điện thoại → bỏ luật đó.
        Toi(12);
        var moi = _h.NhanCam(_lop, D, "Bé An", new TinHieuCam(_gio.Luc.AddSeconds(-12), _gio.Luc, 3, 3, 0, 0, 0, 0, 0, 9, null, BacAi.ToiThieu, 0,
            ["cui", "nham-mat", "dien-thoai"]), Nc());
        Assert.DoesNotContain(moi, c => c.Loai == LoaiCanhBao.NhamMat);
        Assert.Null(Hv.NhamMatTu);
        Assert.Equal(["cui", "nham-mat", "dien-thoai"], HopNhatAi.May(Hv).Cam!.Thieu);
        // soMauMat = 0 không đổi mốc khi bậc vẫn có landmarker.
        Toi(12);
        _h.NhanCam(_lop, D, "Bé An", new TinHieuCam(_gio.Luc.AddSeconds(-12), _gio.Luc, 5, 5, 0, 0, 1, 0, 0, 14, null, BacAi.Nhe, 1, []), Nc());
        var moc = Hv.NhamMatTu;
        Toi(3);
        _h.NhanCam(_lop, D, "Bé An", new TinHieuCam(_gio.Luc.AddSeconds(-3), _gio.Luc, 1, 1, 0, 0, 0, 0, 0, 14, null, BacAi.Nhe, 0, []), Nc());
        Assert.Equal(moc, Hv.NhamMatTu);
    }

    [Theory]
    [InlineData(30, "30 giây")]
    [InlineData(6, "6 giây")]
    [InlineData(60, "1 phút")]
    [InlineData(90, "1,5 phút")]
    [InlineData(120, "2 phút")]
    public void Thoi_luong_tieng_viet(double giay, string mongDoi) => Assert.Equal(mongDoi, HopNhatAi.ThoiLuong(giay));

    [Fact]
    public void Nhom_nhan()
    {
        Assert.True(NhanAi.LaChoi("game", false));
        Assert.False(NhanAi.LaChoi("game", true));
        Assert.True(NhanAi.LaChoi("video", true));
        Assert.True(NhanAi.LaHoc("game", true));
        Assert.False(NhanAi.LaHoc("khac", true));
        Assert.Equal("mạng xã hội / chat", NhanAi.TiengViet("mang-xa-hoi"));
    }
}
