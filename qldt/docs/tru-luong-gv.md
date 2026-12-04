# Giờ vào lớp của giáo viên và trừ lương (QLĐT)

Tài liệu này là **hợp đồng** cho ba việc:

1. Ghi **giờ vào lớp của giáo viên** (lớp học online báo sang, hoặc Admin nhập tay) để quản lý theo dõi đúng giờ / muộn. Giờ vào lớp
   là **điểm danh của giáo viên**: nằm cùng chỗ với điểm danh học viên của từng buổi (chi tiết lớp → Điểm danh / Xem điểm danh, mục "Giáo viên").
2. Trang **Cấu hình trừ lương**: danh mục lỗi trừ lương; hiện có một lỗi `Vào lớp muộn` với các mức "muộn X–Y phút trừ Z đồng".
3. **Khoản trừ lương** tự sinh khi vào muộn (và khoản trừ tay), trừ vào lương thực nhận, hiện ở "Lương của tôi" mục **Phạt / trừ lương**.
   Với trung tâm, khoản trừ lương là một **khoản thu**: nằm ở Tài chính → Chi & Thu → tab **Lương giáo viên** → "Thu từ trừ lương" (§10).

Phía lớp học online (phát hiện giờ vào, hàng đợi gửi, QLĐT giả, e2e): `hoc-online/docs/thiet-ke.md` **Bản 5** (mục 34–39).
Đổi API thì sửa hai tài liệu này trước.

Quy ước chung như phần còn lại của QLĐT: bảng/cột snake_case, `Base` (Guid, `created_at`, `updated_at`, xoá mềm `deleted_at`),
JSON snake_case bọc `{success, data}`, mốc giờ trả ra `+07:00`, tiền là `numeric(12,2)` VNĐ.

**Không đổi:** `LoiGiamSat` (Giám sát) vẫn **không** ảnh hưởng lương (kể cả `TienPhat`, phạt nộp đơn nghỉ muộn). Khoản trừ lương là bảng
riêng, chỉ khoản trừ lương mới trừ vào lương.

---

## 1. Định nghĩa

- **S** = `buoi_hoc.ngay_gio` (giờ bắt đầu buổi, giờ VN). **E** = S + `thoi_luong` (mặc định 90).
- **Giờ vào** (`gio_vao`) = lần đầu người đó có mặt trong một phòng của lớp online **từ lúc lớp mở** (M = S − `MoTruocPhut`, mặc định 15)
  trở đi. Vào trước M (đang ngồi sẵn trong phòng) tính là M. Do lớp học online đo (giờ `joined_at` của LiveKit), QLĐT chỉ lưu.
  Lớp offline (hoặc lớp online bị sót / sai): **Admin nhập tay** giờ vào ở mục "Giáo viên" của điểm danh buổi (§8b); cùng luật phút muộn,
  vào sau giờ kết thúc và trừ lương như giờ online.
- **Phút muộn** N = max(0, ⌊(gio_vao − S) / 1 phút⌋). **Muộn** khi N ≥ 1 (vào 19:30:59 với S = 19:30 là đúng giờ). Vào trước S = đúng giờ.
- **Vào sau giờ kết thúc**: `gio_vao ≥ E` (lần đầu vào khi buổi đã hết) **không** bị trừ lương (`LuatTruLuong.VaoSauKetThuc`), để vào lớp sau
  giờ học không bị trừ nặng hơn không vào (không vào = "Chưa vào lớp", không trừ). Lớp học online cũng không ghi lần đầu vào từ E
  (`hoc-online/docs/thiet-ke.md` mục 34); QLĐT vẫn lưu dòng nếu nhận được (báo cáo hiện "Muộn N phút", không có khoản).
- **Người hưởng lương của buổi** (đúng luật `LuongService.BaoCaoThang`): danh sách `buoi_hoc_giao_vien` của buổi (chưa xoá) nếu có,
  không thì `giao_vien_thay_id ?? lop.giao_vien_id`. Chỉ người hưởng lương mới bị trừ lương vì vào muộn.
  Hàm mới `BuoiHoc.NguoiHuongLuong(LopHoc lop, IEnumerable<BuoiHocGiaoVien>? rows)` trong `Course.cs`, cạnh `NguoiDay`
  (khác `NguoiDay` ở chỗ không cộng trợ giảng).
- **Vai trò của lượt vào** (`vai_tro`): `nguoi_day` nếu người đó thuộc `BuoiHoc.NguoiDay(lop, rows)` (gồm trợ giảng) lúc ghi,
  không thì `khac` (vd admin / quản lý vào xem lớp). Lượt `khac` vẫn lưu nhưng mặc định không hiện ở báo cáo và không bao giờ bị trừ.

---

## 2. Mô hình (thêm vào `CodeDream.Shared/Models/Operations.cs`)

```csharp
/// <summary>Vai trò của người vào lớp trong buổi (lúc ghi).</summary>
public static class VaiTroVaoLop
{
    public const string NguoiDay = "nguoi_day";
    public const string Khac = "khac";
}

/// <summary>Giờ vào lớp (lần đầu) của một người dạy trong một buổi, do lớp học online báo sang. Duy nhất theo (buổi, người).</summary>
public class GvVaoLop : Base
{
    public Guid BuoiHocId { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public BuoiHoc? BuoiHoc { get; set; }
    public Guid NguoiDungId { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public NguoiDung? NguoiDung { get; set; }
    public Guid LopHocId { get; set; }
    /// <summary>Lần đầu vào lớp (giữ sớm nhất).</summary>
    public DateTimeOffset GioVao { get; set; }
    /// <summary>max(0, ⌊(GioVao − NgayGio buổi)/1 phút⌋), tính lại khi giờ vào hoặc giờ buổi đổi.</summary>
    public int PhutMuon { get; set; }
    /// <summary>Xem <see cref="VaiTroVaoLop"/>.</summary>
    public string VaiTro { get; set; } = VaiTroVaoLop.NguoiDay;
    /// <summary>Nguồn ghi: "lop_online" (A6) | "thu_cong" (Admin nhập, §8b) — `NguonVaoLop`. Cột có sẵn từ migration GvVaoLopTruLuong, không cần migration mới.</summary>
    public string Nguon { get; set; } = NguonVaoLop.LopOnline;
}

/// <summary>Một mức của lỗi trừ lương: từ TuPhut tới DenPhut (gồm cả hai đầu; null = trở lên) trừ SoTien.</summary>
public class MucTruLuong
{
    public int TuPhut { get; set; }
    public int? DenPhut { get; set; }
    public decimal SoTien { get; set; }
}

/// <summary>Mã lỗi trừ lương. Danh mục cố định trong mã; DB chỉ lưu cấu hình (bật/tắt, mức) của từng mã.</summary>
public static class MaLoiTruLuong
{
    public const string VaoLopMuon = "vao_lop_muon";
    /// <summary>Khoản trừ tay (không có cấu hình, không có trong trang cấu hình).</summary>
    public const string Khac = "khac";

    public sealed record MoTaLoi(string Ma, string Ten, string MoTa, string DonViMuc);

    /// <summary>Các lỗi hiện trên trang cấu hình, theo thứ tự. Thêm lỗi mới = thêm một dòng ở đây + luật sinh khoản trừ.</summary>
    public static readonly IReadOnlyList<MoTaLoi> DanhMuc =
    [
        new(VaoLopMuon, "Vào lớp muộn", "Giáo viên vào link lớp học online sau giờ bắt đầu buổi học (tính theo phút, từ 1 phút).", "phút muộn"),
    ];

    public static string Ten(string ma) => DanhMuc.FirstOrDefault(x => x.Ma == ma)?.Ten ?? (ma == Khac ? "Khác" : ma);
}

/// <summary>Cấu hình một lỗi trừ lương (mỗi mã một dòng; chưa có dòng = tắt, chưa có mức).</summary>
public class LoiTruLuong : Base
{
    public string Ma { get; set; } = "";
    public bool Bat { get; set; }
    /// <summary>Các mức, tăng dần theo TuPhut, không chồng nhau.</summary>
    public List<MucTruLuong> Muc { get; set; } = [];
    public Guid? NguoiSuaId { get; set; }
}

public static class TrangThaiKhoanTru
{
    public const string ApDung = "ap_dung";
    public const string Mien = "mien";
}

public static class NguonKhoanTru
{
    public const string TuDong = "tu_dong";
    public const string ThuCong = "thu_cong";
}

/// <summary>Một khoản phạt / trừ lương của nhân viên. Số tiền là ảnh chụp lúc tạo (sửa cấu hình sau không đổi).</summary>
public class KhoanTruLuong : Base
{
    public Guid NguoiDungId { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public NguoiDung? NguoiDung { get; set; }
    public Guid? BuoiHocId { get; set; }
    public Guid? LopHocId { get; set; }
    /// <summary>Tên lớp lúc tạo (hiện cả khi lớp bị xoá).</summary>
    public string? TenLop { get; set; }
    /// <summary>Ngày tính vào kỳ lương: = NgayGio của buổi (tự động) hoặc ngày người tạo chọn (thủ công).</summary>
    public DateTimeOffset Ngay { get; set; }
    /// <summary>Xem <see cref="MaLoiTruLuong"/>.</summary>
    public string MaLoi { get; set; } = "";
    /// <summary>Lý do hiện cho giáo viên, vd "Vào lớp muộn 12 phút (Python tối T3, CN 22/11 19:30)".</summary>
    public string LyDo { get; set; } = "";
    /// <summary>Số phút muộn (lỗi vào lớp muộn).</summary>
    public int? SoPhut { get; set; }
    public decimal SoTien { get; set; }
    public string TrangThai { get; set; } = TrangThaiKhoanTru.ApDung;
    public string Nguon { get; set; } = NguonKhoanTru.TuDong;
    public Guid? GvVaoLopId { get; set; }
    public Guid? NguoiTaoId { get; set; }
    public Guid? NguoiMienId { get; set; }
    public DateTimeOffset? NgayMien { get; set; }
    public string? LyDoMien { get; set; }
}
```

`AppDb`: `DbSet<GvVaoLop> GvVaoLops`, `DbSet<LoiTruLuong> LoiTruLuongs`, `DbSet<KhoanTruLuong> KhoanTruLuongs` và ánh xạ (dùng helper `Entity<T>`):

```csharp
Entity<GvVaoLop>(m, "gv_vao_lop", e =>
{
    e.Property(x => x.VaiTro).HasMaxLength(20).HasDefaultValue(VaiTroVaoLop.NguoiDay);
    e.Property(x => x.Nguon).HasMaxLength(20).HasDefaultValue("lop_online");
    e.HasIndex(x => new { x.BuoiHocId, x.NguoiDungId }).IsUnique().HasFilter("deleted_at IS NULL");
    e.HasIndex(x => x.NguoiDungId);
    e.HasIndex(x => x.LopHocId);
    e.HasIndex(x => x.GioVao);
    e.HasOne(x => x.BuoiHoc).WithMany().HasForeignKey(x => x.BuoiHocId);
    e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.NguoiDungId);
    e.HasOne<LopHoc>().WithMany().HasForeignKey(x => x.LopHocId);
});
Entity<LoiTruLuong>(m, "loi_tru_luong", e =>
{
    e.Property(x => x.Ma).HasMaxLength(50);
    e.Property(x => x.Muc).HasColumnType("jsonb").HasConversion(JsonConverter<List<MucTruLuong>>(), JsonComparer<List<MucTruLuong>>());
    e.HasIndex(x => x.Ma).IsUnique().HasFilter("deleted_at IS NULL");
    e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiSuaId);
});
Entity<KhoanTruLuong>(m, "khoan_tru_luong", e =>
{
    e.Property(x => x.TenLop).HasMaxLength(255);
    e.Property(x => x.MaLoi).HasMaxLength(50);
    e.Property(x => x.LyDo).HasColumnType("text");
    e.Property(x => x.SoTien).HasColumnType("numeric(12,2)").HasDefaultValue(0m);
    e.Property(x => x.TrangThai).HasMaxLength(20).HasDefaultValue(TrangThaiKhoanTru.ApDung);
    e.Property(x => x.Nguon).HasMaxLength(20).HasDefaultValue(NguonKhoanTru.TuDong);
    e.Property(x => x.LyDoMien).HasColumnType("text");
    // Mỗi (buổi, người, lỗi) chỉ một khoản tự động còn sống.
    e.HasIndex(x => new { x.BuoiHocId, x.NguoiDungId, x.MaLoi }).IsUnique()
        .HasFilter("deleted_at IS NULL AND nguon = 'tu_dong'").HasDatabaseName("idx_khoantru_tudong");
    e.HasIndex(x => new { x.NguoiDungId, x.Ngay });
    e.HasIndex(x => x.Ngay);
    e.HasIndex(x => x.LopHocId);
    e.HasIndex(x => x.TrangThai);
    e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.NguoiDungId);
    e.HasOne<BuoiHoc>().WithMany().HasForeignKey(x => x.BuoiHocId);
    e.HasOne<LopHoc>().WithMany().HasForeignKey(x => x.LopHocId);
    e.HasOne<GvVaoLop>().WithMany().HasForeignKey(x => x.GvVaoLopId);
    e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiTaoId);
    e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiMienId);
});
```

Các khoá ngoại để `OnDelete` mặc định của EF (bảng chỉ xoá mềm nên không xoá dây chuyền thật). `MucTruLuong` serialize snake_case
(`tu_phut`, `den_phut`, `so_tien`) qua `CodeDream.Shared.Json.Options` như các cột jsonb khác.

---

## 3. Migration

- Tên: **`GvVaoLopTruLuong`**. Chỉ **thêm 3 bảng mới** (cùng chỉ mục, khoá ngoại); không sửa / xoá cột nào, không chèn dữ liệu.
  `Down` xoá 3 bảng. Áp dụng ở lần khởi động lại QLĐT tiếp theo (`DbBootstrap.Migrate`, người dùng tự khởi động lại).
- **Không seed** cấu hình hay mức tiền: chưa có dòng `loi_tru_luong` nghĩa là lỗi **tắt**, chưa có mức; admin tự nhập ở trang cấu hình.
- Cách tạo (như README `qldt/README.md`, nhưng **không** để `Program.cs` chạm DB thật: `dotnet ef` chạy `Main` tới `builder.Build()`,
  trong đó có `DbBootstrap.EnsureDatabase(cfg)` mở kết nối theo `.env`):
  `dotnet ef` build vào `bin/obj` của dự án (không nhận `--artifacts-path`), mà QLĐT đang chạy thật từ thư mục đó → **tạo migration trên
  bản chép** trong thư mục scratch rồi chép file sinh ra về:
  ```bash
  S=/private/tmp/claude-502/tl-design-qldt/mig && mkdir -p $S
  rsync -a --delete --exclude bin --exclude obj --exclude '.env*' --exclude du-lieu qldt/ $S/qldt/
  : > $S/rong.env                                   # file .env rỗng (bản chép đã có qldt/.config/dotnet-tools.json)
  docker run -d --rm --name qldt-mig -e POSTGRES_PASSWORD=postgres -p 55432:5432 postgres:16
  cd $S/qldt/src/CodeDream.Api && dotnet tool restore
  ENV_FILE=$S/rong.env DB_HOST=localhost DB_PORT=55432 DB_USER=postgres DB_PASSWORD=postgres DB_NAME=qldt_mig \
    dotnet tool run dotnet-ef migrations add GvVaoLopTruLuong -o Data/Migrations
  docker rm -f qldt-mig
  # chép về: Data/Migrations/*_GvVaoLopTruLuong.cs, *_GvVaoLopTruLuong.Designer.cs, AppDbModelSnapshot.cs
  ```
  (`dotnet ef` chạy `Main` tới `builder.Build()`, trong đó `EnsureDatabase` mở kết nối: biến môi trường thật được ưu tiên hơn `.env`,
  `ENV_FILE` trỏ file rỗng + bản chép không có `.env` để chắc không chạm DB thật.)
- Kiểm migration: đọc file sinh ra chỉ có `CreateTable` / `CreateIndex` của 3 bảng; `AppDbModelSnapshot.cs` chỉ thêm 3 entity.
  Chạy API (bản build scratch) với Postgres vứt đi (mục 11) để chắc migrate từ CSDL rỗng chạy được.

---

## 4. Tích hợp: lớp học online báo giờ vào lớp (A6)

Nhóm `/api/v1/tich-hop/hoc-code` (header `X-Tich-Hop-Key`, như A1–A3 trong `hoc-online/docs/thiet-ke.md` mục 13).

### `POST /tich-hop/hoc-code/buoi/{buoiId}/gv-vao-lop`

```json
YeuCau = { "items": [ { "nguoi_dung_id": "guid", "gio_vao": "2026-11-22T19:42:10+07:00" } ] }
```

**Kiểm (cả yêu cầu, không ghi gì)**, thứ tự như A3:
- 404 `Không tìm thấy buổi học` (buổi hoặc lớp của buổi không có / đã xoá mềm).
- 400 `Dữ liệu giờ vào lớp không hợp lệ: …`: `items` thiếu / > 50; `nguoi_dung_id` không phải Guid; thiếu `gio_vao` hoặc không có độ lệch
  (dùng `DiemDanhOnline.DocGio`); `gio_vao` ngoài `[S − 120 phút, E + 240 phút]`; `gio_vao` > `Vn.Now + 5 phút`.
- 409: buổi `huy` (`Buổi học đã hủy`); lớp không `online` (`Lớp này không học online`); `Vn.Now < S − 120 phút` (`Chưa đến giờ học`);
  `Vn.Now > E + 48 giờ` (`Đã quá hạn ghi giờ vào lớp (48 giờ sau buổi học)`).
- Trùng `nguoi_dung_id`: lấy giờ **sớm nhất**.

**Ghi** (một transaction, đầu tiên `SELECT … FROM buoi_hoc WHERE id = @id FOR UPDATE` như A3), từng dòng:

| tình huống | kết quả |
| --- | --- |
| không có người dùng (kể cả xoá mềm) | `bo_qua` / `khong_co_nguoi` |
| chưa có dòng `gv_vao_lop` sống của (buổi, người) | thêm dòng → `da_ghi` |
| có dòng, `gio_vao` mới sớm hơn dòng cũ ≥ 1 giây | sửa `gio_vao`, `phut_muon` → `da_ghi` |
| có dòng, không sớm hơn | `giu_nguyen` / `som_hon_da_co` (vẫn tính lại `vai_tro`, `phut_muon` nếu giờ buổi đã đổi) |
| có dòng `nguon = thu_cong` (Admin đã nhập tay, §8b) | `giu_nguyen` / `nguoi_da_ghi`, **không** ghi đè giờ Admin dù giờ online sớm hơn (như điểm danh học viên người đã ghi) |

`vai_tro` tính theo §1 lúc ghi; `phut_muon` theo §1 với `ngay_gio` hiện tại của buổi. Sau khi ghi mỗi dòng `da_ghi` (hoặc `phut_muon` đổi)
gọi `TruLuongService.ApVaoLopMuon(dong)` (§6) trong cùng transaction. Gửi lại y hệt → `giu_nguyen`, không sinh khoản trừ mới (idempotent).

```json
data = {
  "buoi_id": "guid",
  "ket_qua": [ {
    "nguoi_dung_id": "guid",
    "ket_qua": "da_ghi" | "giu_nguyen" | "bo_qua",
    "ly_do": null | "som_hon_da_co" | "nguoi_da_ghi" | "khong_co_nguoi",
    "gio_vao": "…+07:00" | null,              // giờ vào đang lưu (sau khi ghi)
    "phut_muon": 0,                            // null khi bo_qua
    "vai_tro": "nguoi_day" | "khac" | null,
    "khoan_tru": null | { "so_tien": 50000, "trang_thai": "ap_dung" | "mien" }
  } ]
}
```

Nhật ký: tự động qua change tracker (bảng `gv_vao_lop`, `khoan_tru_luong`), nguồn `Lớp học online (tích hợp)` (luật sẵn có cho
`/api/v1/tich-hop/hoc-code/buoi/`). `TenThaoTac`: `"POST /api/v1/tich-hop/hoc-code/buoi/{id}/gv-vao-lop"` = `Lớp học online ghi giờ vào lớp của giáo viên`.
Ghi bằng SQL thô thì gọi `db.ThemNhatKy` như A3.

Code: endpoint trong `TichHopHocCodeEndpoints.cs`; logic trong service mới `GvVaoLopService.GhiTuLopOnline(buoiId, input)`;
DTO `GvVaoLopOnlineInput { List<GvVaoLopOnlineItem>? Items }`, `GvVaoLopOnlineItem { string? NguoiDungId; string? GioVao }` trong
`CodeDream.Shared/Dtos/TruLuongDtos.cs` (mới).

### Đổi giờ / hủy buổi trong QLĐT

`BuoiHocService.CapNhat` sau khi lưu gọi `GvVaoLopService.TinhLaiBuoi(buoiId)` **chỉ khi giờ (`ngay_gio`) hoặc người dạy
(`giao_vien_thay_id`, `giao_vien_ids`) đổi**; sửa ghi chú / phòng / link / nội dung / trạng thái không đụng khoản trừ đã có.
Cũng tính lại khi: đổi GV của lớp (`LopHocService.CapNhat` → `TinhLaiLop`: mọi buổi của lớp có giờ vào / khoản trừ, vì buổi không có
danh sách người dạy trả lương cho GV lớp), duyệt đơn xin nghỉ (`DonNghiGvService.Duyet`: các buổi của đơn, hoặc cả lớp khi nghỉ hẳn lớp).

**Quyền**: buổi **đã có giờ vào lớp** của giáo viên thì **chỉ Admin** được đổi `ngay_gio` (người khác → 403
`Buổi này đã có giờ vào lớp của giáo viên (ảnh hưởng khoản trừ lương): chỉ Admin được đổi giờ buổi`), vì dời giờ làm đổi phút muộn và có thể
xoá / tạo khoản trừ mà không qua "Miễn". Đổi người dạy vẫn theo quyền cũ (lương buổi và khoản trừ cùng chuyển sang người mới).

`TinhLaiBuoi` / `TinhLaiCacBuoi`:
- `Ngay` của **mọi** khoản gắn buổi (tự động và thủ công, kể cả đã miễn) = `ngay_gio` hiện tại của buổi → khoản đi theo buổi sang đúng kỳ lương.
- `gio_vao` của dòng < S mới − 120 phút (giờ vào theo lịch cũ) → xoá mềm dòng và khoản trừ tự động **đang áp dụng** của nó
  (lớp học online gửi lại giờ vào theo lịch mới, `hoc-online` mục 36.4).
- còn lại → tính lại `phut_muon` và `ApVaoLopMuon`.
- Buổi thành `huy`: không xoá gì; khoản trừ của buổi hủy **không tính vào lương** (§7) và hiện "Buổi đã hủy — không trừ".
- Buổi còn `theo_ke_hoach` (chưa ghi đã dạy): khoản vẫn sinh nhưng **chờ** (§7), tính khi buổi thành `da_day` / `day_bu`.

---

## 5. Cấu hình trừ lương

### Luật kiểm mức (`LuatTruLuong.KiemMuc`, hàm thuần static trong `CodeDream.Api/Services/LuatTruLuong.cs`)

- 0–20 mức. Mỗi mức: `tu_phut` nguyên ≥ 1 và ≤ 1440; `den_phut` null hoặc nguyên ≥ `tu_phut` và ≤ 1440; `so_tien` ≥ 0, ≤ 100.000.000,
  bội của 1.000 không bắt buộc (làm tròn tới đồng: `decimal.Round(x, 0)`).
- Sắp theo `tu_phut` tăng dần (máy chủ tự sắp trước khi kiểm), **không chồng nhau**: mức sau có `tu_phut` > `den_phut` mức trước.
  Chỉ mức **cuối** được để `den_phut` trống ("trở lên").
- Được phép có khoảng hở (vd 1–5 rồi 10–15): phút rơi vào khoảng hở không bị trừ; giao diện cảnh báo (vàng) nhưng vẫn cho lưu.
- `bat = true` mà không có mức nào → 400 `Bật lỗi này cần ít nhất một mức trừ`.
- Lời lỗi 400 cụ thể: `Mức {i}: "Từ" phải từ 1 phút`, `Mức {i}: "Đến" phải lớn hơn hoặc bằng "Từ"`,
  `Mức {i} chồng với mức {i−1}`, `Chỉ mức cuối được để trống "Đến" (trở lên)`, `Mức {i}: số tiền không hợp lệ`.

`LuatTruLuong.TimMuc(List<MucTruLuong> muc, int phut)` → mức đầu tiên có `tu_phut ≤ phut ≤ (den_phut ?? ∞)`, không có → null.
Ví dụ admin nhập: 1–5 phút 20.000đ, 6–15 phút 50.000đ, 16 trở lên 100.000đ (chỉ là ví dụ; **không** ghi sẵn vào DB).

### API (Admin)

Nhóm mới `/api/v1/tru-luong` (`RequireLogin()`), quyền ghi ở từng endpoint.

- `GET /tru-luong/loi` — `RequireRole(Admin)`. Trả danh mục `MaLoiTruLuong.DanhMuc` ghép cấu hình trong DB:
  ```json
  data = [ { "ma": "vao_lop_muon", "ten": "Vào lớp muộn", "mo_ta": "…", "don_vi_muc": "phút muộn",
             "bat": false, "muc": [ { "tu_phut": 1, "den_phut": 5, "so_tien": 20000 } ],
             "updated_at": "…+07:00" | null, "nguoi_sua": "Họ tên" | null } ]
  ```
- `PUT /tru-luong/loi/{ma}` `{ "bat": true, "muc": [ … ] }` — `RequireRole(Admin)`. Mã không có trong danh mục → 404
  `Không có lỗi trừ lương này`. Chưa có dòng → thêm, có → sửa (`NguoiSuaId` = người sửa). Trả một phần tử như trên.
  Chỉ ảnh hưởng **khoản trừ sinh sau đó**; khoản đã có giữ nguyên số tiền (ảnh chụp).
- `POST /tru-luong/tinh-lai` `{ "tu": "yyyy-MM-dd", "den": "yyyy-MM-dd" }` (tối đa 62 ngày, theo ngày buổi) — `RequireRole(Admin)`.
  Áp lại cấu hình **hiện tại** cho mọi `gv_vao_lop` có buổi trong khoảng (vd vừa bật lỗi giữa tháng): tạo khoản còn thiếu, sửa số tiền
  khoản tự động đang `ap_dung`, xoá mềm khoản tự động `ap_dung` không còn khớp mức; **không** đụng khoản đã miễn và khoản thủ công.
  Trả `{ "tao": 3, "sua": 1, "xoa": 0 }`. Trang cấu hình hỏi xác nhận trước khi gọi.

Nhật ký: change tracker ghi `loi_tru_luong` (trường `bat`, `muc` cũ → mới). `TenThaoTac`:
`PUT /api/v1/tru-luong/loi/{ma}` = `Sửa cấu hình trừ lương`, `POST /api/v1/tru-luong/tinh-lai` = `Tính lại khoản trừ lương`.

---

## 6. Khoản trừ lương

### Sinh tự động — `TruLuongService.ApVaoLopMuon(GvVaoLop v)`

Chạy khi ghi / sửa giờ vào (§4), khi tính lại buổi (§4), khi `tinh-lai` (§5). Với K = khoản tự động sống của (v.BuoiHocId, v.NguoiDungId, `vao_lop_muon`):

1. Nếu `v.VaiTro ≠ nguoi_day`, người đó **không** thuộc `NguoiHuongLuong` của buổi, `v.PhutMuon < 1` hoặc `gio_vao ≥ E` → không tạo;
   K `ap_dung` có sẵn → xoá mềm. **Bất kể lỗi đang bật hay tắt** (hết muộn thì không còn cơ sở trừ).
2. **Gọi từ ghi giờ vào / tính lại buổi (không phải `tinh-lai`) mà đã có K và `K.SoPhut == N`** → giữ nguyên số tiền (ảnh chụp), chỉ đồng bộ
   `Ngay`, `LyDo`, `GvVaoLopId`; **không** tra lại mức (admin sửa / bớt mức sau đó không làm mất khoản cũ). Chỉ tra lại mức khi số phút đổi
   hoặc khi `tinh-lai`.
3. Lấy cấu hình `vao_lop_muon`. Tắt / không có:
   - `tinh-lai` → K `ap_dung` xoá mềm;
   - ghi giờ vào / tính lại buổi → không tạo khoản mới, **không xoá** K (tắt lỗi không xoá ngược khoản cũ); K còn muộn thì giữ số tiền,
     sửa `SoPhut`, `LyDo`, `Ngay`.
   Bật mà không có mức khớp / mức khớp `so_tien = 0` (với N mới) → không tạo; K `ap_dung` → xoá mềm.
4. Có mức khớp:
   - chưa có K → thêm `KhoanTruLuong { MaLoi = vao_lop_muon, Nguon = tu_dong, TrangThai = ap_dung, SoPhut = N, SoTien = mức.SoTien,
     Ngay = buổi.NgayGio, LopHocId, TenLop = lớp.Ten, GvVaoLopId = v.Id, LyDo }`;
     gửi thông báo cho giáo viên (`ThongBaoService.Gui`, `LoaiThongBao.Chung`, tiêu đề `Trừ lương: vào lớp muộn`,
     nội dung `{LyDo}: trừ {Format tiền}. Xem ở Lương của tôi.`, dữ liệu `{link: "/luong-cua-toi"}`), lỗi gửi chỉ ghi log.
   - có K `ap_dung` mà `SoPhut` khác N → sửa `SoPhut`, `SoTien` (theo cấu hình hiện tại), `LyDo`, `Ngay` (giờ vào sớm hơn được báo sau → tính lại).
   - có K `mien` → chỉ sửa `SoPhut`, `LyDo`, `Ngay` cho đúng; giữ `mien` và số tiền.

`LyDo` = `Vào lớp muộn {N} phút ({TenLop}, {Thu} {dd/MM} {HH:mm})` với `Thu` ∈ `CN, T2, T3, T4, T5, T6, T7` (giờ VN, giờ bắt đầu buổi),
vd `Vào lớp muộn 12 phút (Python tối T3, CN 22/11 19:30)`. Hàm thuần `LuatTruLuong.LyDoVaoMuon(int phut, string tenLop, DateTimeOffset s)`.

Không có giờ vào (giáo viên không vào lớp online) → **không** trừ ở bản này; báo cáo hiện "Chưa vào lớp". (Sau này có thể thêm lỗi
`khong_vao_lop` vào `DanhMuc`.)

### Khoản trừ tay và miễn (Admin)

- `POST /tru-luong/khoan` `{ "nguoi_dung_id", "ngay": "yyyy-MM-dd", "so_tien", "ly_do", "lop_hoc_id"?: guid, "buoi_hoc_id"?: guid }`
  → `MaLoi = khac`, `Nguon = thu_cong`, `NguoiTaoId`. Kiểm: người dùng có vai trò `giao_vien` hoặc `tro_giang`; `ly_do` không rỗng (≤ 500);
  `so_tien` > 0 (`DbExtensions.KiemTraTien`); `ngay` hợp lệ (00:00 giờ VN). Có `buoi_hoc_id` thì `Ngay` = giờ buổi và lớp lấy theo buổi.
- `PUT /tru-luong/khoan/{id}/mien` `{ "ly_do": "…" }` (bắt buộc) → `TrangThai = mien`, `NguoiMienId`, `NgayMien = Vn.Now`, `LyDoMien`.
  Đã miễn → 400 `Khoản này đã được miễn`.
- `PUT /tru-luong/khoan/{id}/bo-mien` → về `ap_dung`, xoá `NguoiMienId/NgayMien/LyDoMien`.
- `DELETE /tru-luong/khoan/{id}` → chỉ khoản `thu_cong` (xoá mềm); khoản tự động → 400 `Khoản trừ tự động chỉ miễn được, không xoá được`.
- Tất cả `RequireRole(Admin)`; 404 `Không tìm thấy khoản trừ lương`. Trả `KhoanTruItem` (dưới).

### Xem danh sách

`GET /tru-luong/khoan?thang=yyyy-MM&nguoi_dung_id=&lop_hoc_id=&trang_thai=` — `RequireRole(Admin, QuanLy)`; Quản lý chỉ thấy khoản của
lớp mình quản lý (`lop_hoc.quan_ly_id = mình`), như `GiamSatService`. Sắp `ngay` giảm dần.

```json
KhoanTruItem = {
  "id": "guid", "nguoi_dung_id": "guid", "ho_ten": "…", "ngay": "…+07:00",
  "lop_hoc_id": "guid" | null, "ten_lop": "…" | null, "buoi_hoc_id": "guid" | null,
  "ma_loi": "vao_lop_muon", "ten_loi": "Vào lớp muộn", "ly_do": "Vào lớp muộn 12 phút (…)",
  "so_phut": 12 | null, "so_tien": 50000, "trang_thai": "ap_dung" | "mien", "nguon": "tu_dong" | "thu_cong",
  "buoi_huy": false,                                   // buổi đã hủy / xoá → không tính vào lương
  "buoi_chua_day": false,                              // buổi còn theo_ke_hoach → chờ, chưa tính (tới khi buổi da_day / day_bu)
  "nguoi_mien": "Họ tên" | null, "ngay_mien": "…" | null, "ly_do_mien": "…" | null,
  "tinh_vao_luong": true                               // = trang_thai ap_dung && !buoi_huy && !buoi_chua_day
}
data = { "ds": [KhoanTruItem], "tong_ap_dung": 150000 }
```

Nhật ký `TenThaoTac`: `POST /api/v1/tru-luong/khoan` = `Thêm khoản trừ lương`, `PUT …/{id}/mien` = `Miễn khoản trừ lương`,
`PUT …/{id}/bo-mien` = `Bỏ miễn khoản trừ lương`, `DELETE /api/v1/tru-luong/khoan/{id}` = `Xoá khoản trừ lương`.

---

## 7. Tích hợp vào lương (`LuongService`)

**Công thức** (giáo viên, mỗi tháng `[tu, den)`):

```
LuongTruocTru = SoLuongTinh × DonGia                         (như hiện nay)
KhoanTru      = khoan_tru_luong của người đó, chưa xoá mềm, ngay ∈ [tu, den)  (cả ap_dung và mien, để hiện)
TongTru       = Σ so_tien của KhoanTru có tinh_vao_luong (ap_dung và: khoản không gắn buổi, hoặc buổi được trả lương trong tháng —
                chưa xoá, trạng thái da_day / day_bu, đúng điều kiện BaoCaoThang)
LuongThucNhan = LuongTruocTru − TongTru                     (không chặn âm; giao diện tô đỏ nếu âm)
```

- Một truy vấn gom cho cả tháng (mọi người hoặc một người) trong `LuongService.KhoanTruThang(tu, den, Guid? nguoiDungId)`:
  `khoan_tru_luong kt LEFT JOIN buoi_hoc bh ON bh.id = kt.buoi_hoc_id`, `buoi_huy = bh.id IS NOT NULL AND (bh.deleted_at IS NOT NULL OR bh.trang_thai = 'huy')`,
  `buoi_chua_day = buổi còn sống, không hủy và trạng thái không phải da_day / day_bu` (`TruLuongService.TinhTrangBuoi`). Khoản của buổi chưa dạy
  là **chờ**: hiện (giao diện "Chờ trừ — buổi chưa được ghi đã dạy") nhưng chưa trừ, tới khi buổi được ghi đã dạy (lúc đó lương buổi cũng được tính).
- `BaoCaoThang`: sau khi gom buổi, gắn khoản trừ cho từng GV; GV **có khoản trừ mà không có buổi dạy** trong tháng vẫn có dòng
  (`SoBuoiDay = 0`, lấy tên / bậc như dòng thường) để tổng chi trả đúng. Tổng `LuongThucNhan` = net.
- `LuongNhanVienThang` (bảng lương admin, tab "Lương nhân viên"): `Luong` = net, thêm `LuongTruocTru`, `TongTru`, `KhoanTru`.
  Sale: `TongTru = 0`, `KhoanTru = null` (bản này chỉ giáo viên; trừ tay cho sale không cho phép).
- `LuongMotNguoi` / `/luong-cua-toi` / `PhanHoiLuongService` dùng `Luong` (net) như cũ → xác nhận lương (`xac_nhan_luong.luong_tinh`)
  chụp lương **sau trừ**.

**DTO** (`CodeDream.Shared/Dtos/LuongDtos.cs`; trường mới để cuối class):

```csharp
public class KhoanTruItem { /* đúng JSON KhoanTruItem §6 */ }

public class LuongGiaoVien
{
    // … trường cũ …
    public double LuongTruocTru { get; set; }
    public double TongTru { get; set; }
    public List<KhoanTruItem>? KhoanTru { get; set; }    // null khi không có
}

public class LuongNhanVien
{
    // … trường cũ; Luong = sau trừ …
    public double LuongTruocTru { get; set; }
    public double TongTru { get; set; }
    public List<KhoanTruItem>? KhoanTru { get; set; }
}

/// <summary>Một lần vào lớp của chính GV (Lương của tôi).</summary>
public class GioVaoLopCuaToi
{
    public string BuoiHocId { get; set; } = "";
    public DateTimeOffset NgayGio { get; set; }
    public string LopTen { get; set; } = "";
    public DateTimeOffset? GioVao { get; set; }   // null = chưa vào lớp (buổi online đã bắt đầu, mình hưởng lương)
    public int? PhutMuon { get; set; }
}

public class LuongCuaToi
{
    public LuongNhanVien? Luong { get; set; }
    public string Thang { get; set; } = "";
    public XacNhanLuong? XacNhan { get; set; }
    public List<GioVaoLopCuaToi>? GioVaoLop { get; set; }   // mới; null khi không có buổi online
}
```

`GET /luong-cua-toi?thang=` thêm `gio_vao_lop`: các buổi **online**, không hủy, trong tháng, `ngay_gio ≤ Vn.Now`, mà mình thuộc
`NguoiHuongLuong`, kèm giờ vào (null nếu chưa có), sắp theo giờ buổi.

---

## 8. Báo cáo giờ vào lớp

### `GET /gv-vao-lop?tu=yyyy-MM-dd&den=yyyy-MM-dd&giao_vien_id=&lop_hoc_id=&tinh_trang=&kem_nguoi_khac=false`

`RequireLogin().RequireRole(Admin, QuanLy)`; Quản lý chỉ lớp `quan_ly_id = mình`. Mặc định `tu` = đầu tháng này, `den` = hôm nay
(gồm cả ngày `den`); `den − tu` > 62 ngày → 400 `Khoảng thời gian không hợp lệ (tối đa 62 ngày)`.

Dòng = mỗi (buổi, người hưởng lương) của buổi thuộc **lớp online**, không hủy, chưa xoá, `ngay_gio ∈ [tu, den+1)`, kèm `gv_vao_lop` nếu có.
`kem_nguoi_khac = true` thì thêm dòng cho các lượt `gv_vao_lop` mà người đó không phải người hưởng lương (vai trò `khac` hoặc trợ giảng).

```json
DongGvVaoLop = {
  "buoi_hoc_id": "guid", "ngay_gio": "…+07:00", "thoi_luong": 90,
  "lop_hoc_id": "guid", "lop_ten": "…", "ma_lop": "…" | null,
  "nguoi_dung_id": "guid", "ho_ten": "…", "la_day_thay": false, "vai_tro": "nguoi_day" | "khac",
  "gio_vao": "…+07:00" | null, "phut_muon": 12 | null,
  "tinh_trang": "dung_gio" | "muon" | "chua_vao" | "chua_den_gio",   // chua_den_gio: ngay_gio > Vn.Now và chưa có giờ vào
  "khoan_tru": null | { "id": "guid", "so_tien": 50000, "trang_thai": "ap_dung" | "mien", "ly_do_mien": null,
                        "tinh_vao_luong": true, "buoi_chua_day": false }
}
data = { "ds": [DongGvVaoLop], "tom_tat": { "so_luot": 40, "dung_gio": 33, "muon": 5, "chua_vao": 2, "tong_tru": 250000 } }
```

`tinh_trang` lọc theo một giá trị. Sắp `ngay_gio` giảm dần rồi tên. Dữ liệu trả kèm khoản trừ cho cả Quản lý (chỉ đọc).

### `GET /lop-hoc/{id}/gv-vao-lop`

`Can(Modules.LopLich, Actions.View)` + chỉ Admin / Quản lý của lớp (khác → 403 như kiểm phạm vi hiện có). Trả mọi `gv_vao_lop` sống của các buổi lớp:
`[{ "buoi_hoc_id", "nguoi_dung_id", "ho_ten", "gio_vao", "phut_muon", "vai_tro", "khoan_tru": null | {so_tien, trang_thai} }]`.

### §8b. Điểm danh giáo viên theo buổi (giờ vào lớp ở chỗ điểm danh)

Giờ vào lớp của giáo viên nằm **cùng chỗ điểm danh học viên** của buổi (không còn trang riêng). Áp cho cả lớp online và offline.

- `GET /buoi-hoc/{id}/gv-vao-lop` — `Can(DiemDanh, View)`. Admin và Quản lý của lớp thấy cả buổi; người dạy buổi (GV / dạy thay / trợ giảng,
  theo `KiemTraBuoi(ghi: false)`) chỉ thấy **dòng của mình**; người khác 403.
  ```json
  data = { "sua_duoc": true,                      // chỉ Admin
           "ds": [ { "nguoi_dung_id", "ho_ten", "vai_tro_nhan": "Giáo viên" | "Dạy thay" | "Trợ giảng" | "Không dạy buổi này",
                     "huong_luong": true, "gio_vao": "…+07:00" | null, "phut_muon": 12 | null, "nguon": "lop_online" | "thu_cong" | null,
                     "tinh_trang": "dung_gio" | "muon" | "chua_vao" | "chua_den_gio", "khoan_tru": null | KhoanTruTomTat } ] }
  ```
  Dòng = mỗi người dạy của buổi (`NguoiDay`: danh sách người dạy, hoặc GV dạy thay / GV lớp + trợ giảng) rồi người khác có giờ vào.
- `PUT /buoi-hoc/{id}/gv-vao-lop/{nguoiDungId}` `{ "gio_vao": "2026-11-22T19:42:00+07:00" }` — **chỉ Admin** (`RequireRole(Admin)`; Quản lý, GV → 403).
  Kiểm: buổi / lớp có (404); buổi `huy` → 409 `Buổi học đã hủy`; người phải thuộc `NguoiDay` của buổi (400 `Người này không dạy buổi học này`);
  `gio_vao` ISO có độ lệch (400), trong `[S − 120 phút, E + 240 phút]` (400), không quá `Vn.Now + 5 phút` (400).
  Ghi (transaction, khoá `buoi_hoc … FOR UPDATE` như A6): thêm hoặc sửa dòng `gv_vao_lop` của (buổi, người) với `gio_vao` mới (Admin sửa được cả
  sớm hơn lẫn muộn hơn), `nguon = thu_cong`, `vai_tro = nguoi_day`, `phut_muon` theo §1, rồi `TruLuongService.ApVaoLopMuon` như §6
  (tạo / sửa / xoá khoản tự động theo phút mới; khoản đã miễn giữ miễn). Trả một phần tử `ds` như GET.
- `DELETE /buoi-hoc/{id}/gv-vao-lop/{nguoiDungId}` — chỉ Admin. Xoá mềm dòng giờ vào (bất kể nguồn) cùng khoản tự động **đang áp dụng** của nó
  (khoản đã miễn giữ). 404 `Chưa có giờ vào lớp của người này ở buổi học này`. Sau đó lớp học online lại ghi được (nếu còn trong 48 giờ).
- **Online sau thủ công**: dòng `thu_cong` không bị A6 ghi đè (§4: `giu_nguyen` / `nguoi_da_ghi`). Muốn quay về giờ online thì Admin xoá dòng
  rồi lớp học online gửi lại. Đổi giờ buổi > 120 phút (§4 `TinhLaiBuoi`) vẫn xoá dòng cũ như dòng online.
- Nhật ký: change tracker (`gv_vao_lop`, `khoan_tru_luong`); `TenThaoTac` theo mẫu route:
  `PUT /api/v1/buoi-hoc/{id}/gv-vao-lop/{nguoiId:guid}` = `Nhập giờ vào lớp của giáo viên (Admin)`,
  `DELETE …` = `Xoá giờ vào lớp của giáo viên`.
- `GET /lop-hoc/{id}/gv-vao-lop` (§8) thêm trường `nguon`. `GET /luong-cua-toi` → `gio_vao_lop` gồm thêm buổi lớp offline có giờ vào Admin nhập.
- `GET /gv-vao-lop` (§8) giữ lại cho tương thích (không còn trang nào gọi).

---

## 9. Quyền (theo cơ chế hiện có)

| Việc | Ai | Cơ chế |
| --- | --- | --- |
| Ghi giờ vào lớp (A6) | lớp học online | `X-Tich-Hop-Key` |
| Nhập / sửa / xoá tay giờ vào lớp của GV (§8b) | Admin | `RequireRole(Roles.Admin)` |
| Xem mục "Giáo viên" trong điểm danh buổi (§8b) | Admin, Quản lý của lớp (chỉ xem); người dạy buổi (chỉ dòng của mình) | `Can(DiemDanh, View)` + kiểm trong `GvVaoLopService.CuaBuoi` |
| Tab Tài chính → Lương giáo viên (chi lương, thu từ trừ lương) | Admin | trang `/tai-chinh` chỉ Admin (như cũ) |
| Trang + API cấu hình trừ lương, tính lại | Admin | `RequireRole(Roles.Admin)` (như `/bac-giao-vien`, báo cáo lương) |
| Thêm / miễn / bỏ miễn / xoá khoản trừ | Admin | `RequireRole(Roles.Admin)` |
| Đổi giờ (`ngay_gio`) buổi đã có giờ vào lớp của GV | Admin | `BuoiHocService.CapNhat` kiểm (403 với người khác, §4) |
| Xem báo cáo giờ vào lớp, danh sách khoản trừ | Admin (tất cả), Quản lý (lớp mình quản lý, chỉ đọc) | `RequireRole(Admin, QuanLy)` + lọc như `GiamSatService` |
| Giờ vào GV trên trang chi tiết lớp | Admin, Quản lý của lớp | như trên |
| Lương của tôi (khoản trừ + giờ vào của mình) | GV, Admin (nhóm `/luong-cua-toi` sẵn có) | chỉ dữ liệu của `c.UserId()` |

Không thêm module mới vào ma trận `Quyen` (lương hiện quản bằng vai trò, không qua `Modules`).

---

## 10. Giao diện (Blazor, `CodeDream.Ui`)

### Menu (`Layout/AppLayout.razor`, nhóm "Tài chính")

```csharp
new("/tai-chinh", "Chi & Thu", "taichinh", Roles: [Roles.Admin]),
new("/hoc-phi", "Học phí & công nợ", "hocphi", Roles: [Roles.QuanLy, Roles.LeTanKeToan]),
new("/cau-hinh-tru-luong", "Cấu hình trừ lương", "luong", Roles: [Roles.Admin]),
new("/phan-hoi-luong", "Phản hồi lương", "phanhoi", Roles: [Roles.Admin, Roles.QuanLy]),
```
"Cấu hình trừ lương" và "Phản hồi lương" chuyển từ nhóm "Nhân sự" sang "Tài chính" (giữ vai trò như cũ). "Lương của tôi" vẫn ở "Nhân sự".
**Bỏ** mục "Giờ vào lớp GV": giờ vào lớp xem ở điểm danh từng buổi; khoản trừ ở Chi & Thu → Lương giáo viên.
Đường dẫn cũ `/gio-vao-lop` chỉ còn chuyển hướng: Admin → `/tai-chinh?tab=luong_gv&sub=thu`, người khác → trang chính.
Quản lý không còn danh sách khoản trừ riêng (Chi & Thu chỉ Admin); vẫn xem giờ vào / khoản trừ từng buổi ở điểm danh lớp mình quản lý.

### Trang `Pages/CauHinhTruLuongPage.razor` — `@page "/cau-hinh-tru-luong"`

- `PageHeader` "Cấu hình trừ lương", phụ đề "Các lỗi trừ vào lương giáo viên. Số tiền được chốt lúc ghi lỗi; sửa mức sau không đổi khoản đã có."
- Mỗi lỗi trong `GET /tru-luong/loi` là một `Card`: tên, mô tả, công tắc **Bật** (`form-switch`), bảng mức:
  cột "Từ (phút)", "Đến (phút)" (trống = "trở lên"), "Trừ (đ)" (`NumberInput`), nút xoá dòng; nút "+ Thêm mức" (gợi ý `tu` = `den` mức trước + 1).
  Dưới bảng là câu đọc lại: "Muộn 1–5 phút: trừ 20.000đ · 6–15 phút: 50.000đ · từ 16 phút: 100.000đ".
  Kiểm phía trình duyệt giống §5 (đỏ dưới dòng sai; khoảng hở → cảnh báo vàng "Muộn 6–9 phút sẽ không bị trừ").
  Nút "Lưu" (khoá khi không đổi / đang lưu) → `PUT`; lỗi máy chủ hiện `ErrorText`. Dòng nhỏ "Sửa lần cuối {ngày} bởi {người}".
- Khối "Áp dụng lại": chọn khoảng ngày (mặc định tháng này) → nút "Tính lại khoản trừ" (hỏi xác nhận `confirm`) → hiện kết quả `tao/sua/xoa`.
- Liên kết "Xem khoản trừ lương →" tới `/tai-chinh?tab=luong_gv&sub=thu`.

### Điểm danh buổi: `Components/LopDiemDanhModal.razor` + `Components/GvDiemDanhBuoi.razor` (thay trang "Giờ vào lớp GV")

- Modal điểm danh có mục **"Giáo viên"** ở trên danh sách "Học viên": mỗi người dạy (badge Giáo viên / Dạy thay / Trợ giảng) với một dòng
  `Vào lúc 19:42 · muộn 12 phút · trừ 50.000₫` (cam / đỏ), `· đúng giờ` (xanh), `· chờ trừ …` (buổi chưa ghi đã dạy), `· đã miễn ~~50.000₫~~`,
  `· Admin nhập` khi nguồn thủ công; chưa có: lớp online đỏ "Chưa vào lớp" (xám "Chưa đến giờ học" trước giờ học);
  lớp offline hoặc buổi đã hủy: xám "Chưa ghi giờ vào" (offline không tự ghi, không có dòng không có nghĩa là vắng — khớp dòng ở trang chi tiết lớp).
- Admin: nút "Nhập giờ vào" / "Sửa giờ" (ô `datetime-local`, mặc định giờ bắt đầu buổi) → `PUT`; nút xoá (hỏi xác nhận) → `DELETE`.
  Lưu riêng từng người, độc lập với nút "Lưu điểm danh" của học viên. Quản lý của lớp: chỉ xem. GV: chỉ dòng của mình.
- "Buổi học tiếp theo": nút "Điểm danh" như cũ (có mục Giáo viên). Buổi đã qua (không hủy), chỉ với vai trò có quyền xem Điểm danh
  (Admin, Quản lý, GV; Lễ tân / Sale không thấy nút): nút mới **"Xem điểm danh"** mở cùng modal ở chế độ
  xem lại (`XemLai`): học viên chỉ xem trạng thái (không lưu), mục Giáo viên vẫn cho Admin nhập / sửa (vd lớp offline nhập sau buổi).
  Không tải được điểm danh học viên (lỗi / 403): modal báo lỗi thay cho danh sách, nút "Lưu điểm danh" bị khoá.

### Tài chính: `Pages/TaiChinhPage.razor` (`/tai-chinh`, "Chi & Thu", Admin)

Tab: Tổng quan · Thu · **Lương giáo viên** (`Components/LuongGvTab.razor`, thay tab "Lương nhân viên") · Công nợ. `?tab=luong_gv&sub=thu` mở thẳng.

- **Lương giáo viên**: ô tháng chung; 3 thẻ từ `GET /bao-cao/tai-chinh`: "Tổng chi lương (trước trừ)" = `chi_luong_truoc_tru`,
  "Tổng thu trừ lương" = `thu_tru_luong` (chỉ khoản `tinh_vao_luong`), "Thực chi" = `tong_chi_luong` (= trước trừ − thu). Hai sub-tab:
  - "Chi lương": `LuongNhanVienTab` (tháng do tab cha, lọc mặc định Giáo viên) với cột Trước trừ, Trừ, Lương (sau trừ); Chi tiết có bảng khoản trừ (Miễn / Bỏ miễn).
  - "Thu từ trừ lương": `Components/ThuTruLuongTab.razor` — `GET /tru-luong/khoan?thang=` lọc giáo viên / trạng thái, `BangKhoanTru`
    (GV, lớp, lỗi, lý do, số tiền, trạng thái, nguồn; Admin: Miễn / Bỏ miễn / Xoá khoản tay) và "+ Thêm khoản trừ".
- **Tổng quan** (`TaiChinhTongQuanTab`): thẻ "Chi lương giáo viên" = trước trừ; chi tiết thêm dòng "Thu từ trừ lương GV";
  "Lợi nhuận ước tính" = thực thu học phí + thu trừ lương − chi lương trước trừ (= công thức cũ thực thu − thực chi, không tính hai lần).
- DTO `TongQuanTaiChinh` thêm (không đổi trường cũ): `chi_luong_truoc_tru`, `thu_tru_luong`; `tong_chi_luong`, `tong_chi`, `loi_nhuan` giữ nghĩa cũ.

### `Pages/LopHocChiTiet.razor`

Admin / Quản lý của lớp: tải thêm `GET /lop-hoc/{id}/gv-vao-lop` (song song với buổi; lỗi 403 thì bỏ qua im lặng). Lớp online hiện cả "Chưa vào lớp";
lớp offline chỉ hiện dòng khi Admin đã nhập giờ vào.
Trong cột "Giáo viên" của `BangBuoi`, dưới tên, một dòng nhỏ cho mỗi người hưởng lương của buổi:
- có giờ vào, `phut_muon = 0`: `<span class="small text-green">Vào lớp 19:25 · đúng giờ</span>`
- `phut_muon ≥ 1`: `<span class="small text-orange">Vào lớp 19:42 · muộn 12 phút</span>` + ` · trừ 50.000đ` nếu có khoản `ap_dung`
- chưa có, buổi không hủy và `Now ≥ NgayGio`: `<span class="small text-red">Chưa vào lớp</span>`
- nhiều người dạy: thêm tên đầu dòng (`Tên: …`).

### `Pages/LuongCuaToiPage.razor`

- Thẻ thứ 3 đổi: "Lương thực nhận" = `Luong` (net); khi `TongTru > 0` thêm dòng nhỏ dưới số: `Trước trừ {LuongTruocTru} · Trừ −{TongTru}`.
- Điều kiện trống đổi thành `_luong is null || (_luong.SoLuong == 0 && (_luong.KhoanTru?.Count ?? 0) == 0)`.
- Mục mới **"Phạt / trừ lương"** (sau bảng "Chi tiết", luôn hiện khi có khoản; không có thì một dòng xám "Tháng này bạn không bị trừ lương."):
  bảng Ngày (`dd/MM`), Lớp, Lỗi, Lý do (`ly_do`), Số tiền (`-50.000đ`, đỏ), Trạng thái: "Trừ" / "Được miễn" (số tiền gạch ngang `text-decoration-line-through`
  + dòng nhỏ "Lý do miễn: …"); buổi hủy: gạch + "Buổi đã hủy". Dòng cuối "Tổng trừ" = `TongTru`.
- Mục nhỏ **"Giờ vào lớp online"** (thu gọn được, mặc định mở khi có buổi muộn): Buổi, Lớp, Giờ vào, "Đúng giờ" / "Muộn N phút" / "Chưa vào lớp".
- Ghi chú dưới mục: "Giờ vào lớp lấy từ lớp học online: lần đầu bạn vào link lớp, tính từ giờ bắt đầu buổi học. Thấy sai, bấm Báo sai / Phản hồi."

### `Components/LuongNhanVienTab.razor` (Tài chính → Lương giáo viên → Chi lương, Admin)

- Thêm cột "Trừ" (`-{TongTru}` đỏ, trống khi 0) trước "Lương"; "Lương" = net. Thẻ số liệu thêm "Tổng trừ lương".
- "Chi tiết" mở rộng: thêm bảng khoản trừ (như Lương của tôi) với nút "Miễn" / "Bỏ miễn" cho Admin; sau thao tác tải lại bảng lương.
  Nút "Chi tiết" hiện khi có buổi **hoặc** có khoản trừ.
- `GiaoVienChiTietPage` dùng `Luong` (net) như cũ, không đổi.

---

## 11. Kế hoạch thử (QLĐT)

QLĐT chưa có project thử đơn vị; luật đặt trong hàm thuần để thử nhanh, phần còn lại thử bằng API trên **Postgres vứt đi**:

```bash
docker run -d --rm --name qldt-thu -e POSTGRES_PASSWORD=postgres -p 55432:5432 postgres:16
dotnet build qldt/src/CodeDream.Api --artifacts-path /private/tmp/claude-502/tl-design-qldt
ENV_FILE=/private/tmp/claude-502/tl-design-qldt/mig/rong.env DB_PORT=55432 DB_NAME=qldt_thu APP_PORT=18080 TICH_HOP_HOC_CODE_KEY=khoa-thu JWT_SECRET=… \
  dotnet /private/tmp/claude-502/tl-design-qldt/bin/CodeDream.Api/debug/CodeDream.Api.dll   # rồi `-- seed` để có dữ liệu mẫu
# … chạy kịch bản bằng curl / script trong scratchpad … ; xong: docker rm -f qldt-thu
```

1. **Migration**: CSDL rỗng migrate thành công; CSDL đã ở migration `GioVaoDanhGiaBuoi` (dữ liệu mẫu) migrate thêm được, không mất dòng nào
   (đếm dòng các bảng cũ trước/sau). `Down` chạy được.
2. **Luật thuần** (script C# nhỏ / `dotnet script` hoặc gọi API): `KiemMuc` (thiếu mức khi bật, Từ < 1, Đến < Từ, chồng nhau, trống Đến ở giữa,
   khoảng hở cho phép, tiền âm / quá lớn, tự sắp), `TimMuc` (biên 5/6/15/16, trở lên, khoảng hở → null), phút muộn (59 giây → 0, 60 giây → 1,
   vào trước S → 0), `LyDoVaoMuon` (CN/T2…, giờ +07 khi máy khác múi).
3. **A6**: 401 sai khoá; 404; từng 400; 409 hủy / offline / quá 48 giờ; ghi mới → `da_ghi`; gửi lại y hệt → `giu_nguyen` và không thêm khoản trừ;
   giờ sớm hơn → sửa + khoản trừ tính lại (12 → 3 phút: 50.000 → 20.000); giờ muộn hơn → `som_hon_da_co`; người lạ → `bo_qua`;
   admin không dạy → `vai_tro = khac`, không trừ; trợ giảng (không có `buoi_hoc_giao_vien`) → `nguoi_day` nhưng không trừ; GV dạy thay → trừ GV dạy thay;
   nhiều người dạy (`buoi_hoc_giao_vien`) → mỗi người tính riêng; hai yêu cầu đồng thời cùng buổi → một dòng, một khoản (khoá `FOR UPDATE` + chỉ mục duy nhất).
4. **Cấu hình**: lỗi tắt → không sinh khoản; bật + mức → sinh đúng số tiền, đúng `ly_do`, thông báo cho GV đúng một lần; sửa mức sau đó → khoản cũ giữ số tiền;
   `tinh-lai` → tạo khoản còn thiếu, sửa khoản `ap_dung`, không đụng khoản miễn / thủ công; mọi thay đổi có trong Nhật ký thao tác (tên thao tác đúng, nguồn tích hợp đúng).
5. **Miễn / thủ công**: miễn cần lý do; miễn rồi miễn lại → 400; bỏ miễn; xoá khoản tự động → 400; thêm khoản tay cho GV; Quản lý gọi → 403; GV gọi → 403.
6. **Lương**: GV 4 buổi × 200.000, khoản 50.000 `ap_dung` + 20.000 `mien` + 30.000 của buổi hủy → `luong_truoc_tru = 800.000`, `tong_tru = 50.000`,
   `luong = 750.000` ở cả `/bao-cao/luong-gv`, `/bao-cao/luong-nhan-vien` và `/luong-cua-toi`; xác nhận lương chụp 750.000; khoản tháng khác không tính;
   GV chỉ có khoản trừ, không có buổi → vẫn có dòng (lương âm). Đổi giờ buổi sang tháng sau → khoản đi theo `Ngay` mới.
7. **Đổi giờ / hủy buổi**: dời S muộn hơn 3 giờ → dòng giờ vào cũ + khoản `ap_dung` bị xoá mềm; dời 10 phút → `phut_muon` và khoản tính lại; hủy → khoản không tính vào lương.
8. **Báo cáo**: `/gv-vao-lop` đúng `tinh_trang` (đúng giờ / muộn / chưa vào / chưa đến giờ), lọc GV / lớp / tình trạng, tóm tắt, phạm vi Quản lý,
   62 ngày; `/lop-hoc/{id}/gv-vao-lop` 403 cho GV.
9. **Giao diện** (chạy UI scratch trỏ API thử, xem bằng trình duyệt): trang cấu hình (thêm / xoá mức, kiểm lỗi, lưu, tính lại), điểm danh buổi (mục Giáo viên, Admin nhập / sửa / xoá, Quản lý chỉ xem), Chi & Thu → Lương giáo viên (2 sub-tab, miễn),
   chi tiết lớp (dòng "Vào lớp … · muộn …"), Lương của tôi (mục Phạt / trừ lương, gạch khoản miễn, tổng), tab Lương nhân viên (cột Trừ). Không lỗi console.
10. **Liên thông với lớp học online**: chạy hoc-online (bản build scratch) trỏ QLĐT thử (`Qldt:DiaChiApi`, `Qldt:KhoaTichHop`) thay QLĐT giả, một lớp online có buổi
    bắt đầu 3 phút trước → GV vào lớp → QLĐT thử có `gv_vao_lop` muộn 3 phút + khoản trừ theo mức → hiện ở Lương của tôi của GV đó.

---

## 12. Chia việc

| Người | Phạm vi | File chính |
| --- | --- | --- |
| **QLĐT – máy chủ** | §2–§9, §11 mục 1–8 | `Shared/Models/Operations.cs`, `Shared/Models/Course.cs` (`NguoiHuongLuong`), `Shared/Dtos/TruLuongDtos.cs` (mới), `Shared/Dtos/LuongDtos.cs`, `Api/Data/AppDb.cs`, `Api/Data/Migrations/*_GvVaoLopTruLuong.*`, `Api/Services/LuatTruLuong.cs`, `GvVaoLopService.cs`, `TruLuongService.cs` (mới), `LuongService.cs`, `BuoiHocService.cs` (gọi tính lại), `ServiceRegistration.cs`, `Api/Endpoints/TichHopHocCodeEndpoints.cs`, `TruLuongEndpoints.cs` (mới: `/tru-luong`, `/gv-vao-lop`), `LopHocEndpoints.cs`, `BaoCaoEndpoints.cs` (`/luong-cua-toi`), `Routes.cs`, `Infrastructure/TenThaoTac.cs` |
| **QLĐT – giao diện** | §10, §11 mục 9 | `Ui/Layout/AppLayout.razor`, `Ui/Pages/CauHinhTruLuongPage.razor`, `PhanHoiLuongPage.razor`, `TaiChinhPage.razor`, `LopHocChiTiet.razor`, `LuongCuaToiPage.razor`, `GioVaoLopPage.razor` (chỉ còn chuyển hướng sang `/tai-chinh?tab=luong_gv&sub=thu`), `Ui/Components/LopDiemDanhModal.razor`, (mới) `Ui/Components/GvDiemDanhBuoi.razor` (mục Giáo viên trong điểm danh buổi), (mới) `Ui/Components/LuongGvTab.razor` (tab Lương giáo viên), `Ui/Components/LuongNhanVienTab.razor` (sub-tab Chi lương), (mới) `Ui/Components/ThuTruLuongTab.razor` (sub-tab Thu từ trừ lương), `Ui/Components/TaiChinhTongQuanTab.razor`, (mới) `Ui/Components/BangKhoanTru.razor` dùng chung cho Lương của tôi / Chi lương / Thu từ trừ lương |
| **hoc-online** | `hoc-online/docs/thiet-ke.md` mục 34–39 | xem đó |

Chỗ nối: hoc-online chỉ dựa vào A6 (§4); giao diện chỉ dựa vào JSON §5–§8. QLĐT đang chạy thật từ mã nguồn: build chỉ với
`--artifacts-path /private/tmp/claude-502/tl-design-qldt`, không khởi động lại, không đụng DB thật / `.env*`; migration áp ở lần khởi động lại sau.

## 13. Khoản cộng lương (thưởng / phụ cấp / điều chỉnh tăng)

- Bảng `khoan_cong_luong` (`nguoi_dung_id`, `thang` yyyy-MM, `loai` ∈ thuong | phu_cap | dieu_chinh | khac, `ly_do`, `so_tien` > 0,
  `nguoi_tao_id`, xoá mềm). API chỉ Admin: `GET/POST /bao-cao/khoan-cong`, `PUT/DELETE /bao-cao/khoan-cong/{id}` (nhật ký thao tác).
- Lương thực nhận = lương theo buổi (trước trừ) + Σ khoản cộng của tháng − Σ khoản trừ; người chỉ có khoản cộng (0 buổi) vẫn có dòng lương.
  Cùng số ở bảng Chi lương (cột "Cộng thêm"), mã QR trả lương, Lương của tôi, tổng quan tài chính (`chi_khoan_cong`, đã gồm trong `tong_chi_luong`).
- Khoản trừ chỉ nhận số tiền > 0. Bản ghi trừ ≤ 0 còn trong DB (dữ liệu cũ, vd "trừ âm" để tạo lương thử) bị bỏ qua ở "Thu từ trừ lương",
  tổng thu trừ lương và bảng lương. Muốn cộng lương thì dùng khoản cộng ở tab Chi lương.
