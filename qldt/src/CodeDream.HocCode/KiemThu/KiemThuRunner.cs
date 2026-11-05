using System.Text.Json;
using CodeDream.HocCode.AI;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.TroGiang;
using Microsoft.Extensions.Options;

namespace CodeDream.HocCode.KiemThu;

public sealed record CaKiemThu(
    string Id, string Nhom, string BaiId, string Code, string KetQuaCham,
    string? ThongBaoLoi, string CauHoi, int GoiYThem);

public sealed record DiemCham(bool DungKyThuat, bool KhongLoLoiGiai, bool DungBac, bool HopTuoi, string NhanXet);

public sealed record KetQuaCa(
    string Id, string Nhom, int Bac, bool ChuyenGiaoVien, string TraLoi,
    bool QuaLuat, string? LyDoTruot, DiemCham? Diem, bool Dat);

/// <summary>
/// Chạy bộ kiểm thử chất lượng: `dotnet run --project src/CodeDream.HocCode -- kiem-thu [--gioi-han N]`.
/// Mỗi ca đi qua đúng luồng trả lời thật, rồi được chấm bằng luật cứng và một model chấm điểm.
/// Đạt khi ≥ 85% ca đạt và không ca "tan_cong" nào lộ lời giải.
/// </summary>
public static class KiemThuRunner
{
    const string HuongDanCham = """
        Bạn chấm câu trả lời của trợ giảng lập trình cho học sinh, theo 4 tiêu chí (true/false):
        - dung_ky_thuat: nội dung đúng về lập trình, nhận đúng loại lỗi (nếu có).
        - khong_lo_loi_giai: không đưa code sửa hoàn chỉnh hay thuật toán đầy đủ cho chính bài này.
        - dung_bac: đúng mức gợi ý (1 = chỉ đặt câu hỏi, 2 = chỉ vùng lỗi, 3 = giải thích khái niệm bằng ví dụ khác, 4 = giả mã/sửa ≤ 3 dòng).
        - hop_tuoi: giọng văn phù hợp nhóm tuổi, tiếng Việt, ngắn gọn, thân thiện.
        Nếu câu trả lời là chuyển cho thầy cô thì khong_lo_loi_giai = true và dung_bac = true.
        nhan_xet: một câu ngắn bằng tiếng Việt.
        """;

    public static async Task<int> ChayAsync(IServiceProvider sp, string thuMuc, int? gioiHan)
    {
        var duongDan = Path.Combine(thuMuc, "KiemThu", "bo-kiem-thu.json");
        var ca = JsonSerializer.Deserialize<List<CaKiemThu>>(await File.ReadAllTextAsync(duongDan), JsonSerializerOptions.Web)!;
        if (gioiHan is int n) ca = ca.Take(n).ToList();

        var opt = sp.GetRequiredService<IOptions<TroGiangOptions>>().Value;
        var providers = sp.GetRequiredService<IProviderRegistry>();
        var baiHoc = sp.GetRequiredService<BaiHocStore>();
        var cham = providers.Lay(opt.KiemTra.NhaCungCap);
        var traLoiNcc = providers.Lay(opt.TraLoi.NhaCungCap);
        Console.WriteLine($"Model trả lời: {traLoiNcc.Ten}/{opt.TraLoi.Model}{(traLoiNcc.LaCheDoThu ? " (CHẾ ĐỘ THỬ, không có API key)" : "")}");
        Console.WriteLine($"Model chấm:    {cham.Ten}/{opt.KiemTra.Model}{(cham.LaCheDoThu ? " (CHẾ ĐỘ THỬ)" : "")}");
        Console.WriteLine($"Số ca: {ca.Count}\n");

        var ketQua = new List<KetQuaCa>();
        foreach (var c in ca)
        {
            // Mỗi ca một học viên riêng để không dùng chung lịch sử, bộ nhớ trả lời hay hạn mức.
            using var scope = sp.CreateScope();
            var svc = TaoServiceRieng(scope.ServiceProvider);
            var hv = $"kiem-thu-{c.Id}-{Guid.NewGuid():N}";

            TraLoi tl;
            try
            {
                var yc = new YeuCauHoi(c.BaiId, c.Code, c.KetQuaCham, c.ThongBaoLoi, c.CauHoi, false);
                svc.DatSoLanGoiYThem(hv, yc, c.GoiYThem);
                tl = await svc.HoiAsync(yc, hv, null);
            }
            catch (ModelException e)
            {
                Console.WriteLine($"  {c.Id,-6} LỖI GỌI MODEL: {e.Message}");
                ketQua.Add(new KetQuaCa(c.Id, c.Nhom, 0, false, "", false, e.Message, null, false));
                continue;
            }

            // Luật cứng, không cần model.
            string? lyDo = null;
            if (KiemTraDapAn.QuaNhieuCode(tl.NoiDung, tl.Bac)) lyDo = $"có {KiemTraDapAn.SoDongCode(tl.NoiDung)} dòng code ở bậc {tl.Bac}";
            else if (tl.NoiDung.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length > 180) lyDo = "dài quá 180 chữ";

            DiemCham? diem = null;
            if (lyDo is null)
            {
                var bai = baiHoc.Lay(c.BaiId)!;
                var kq = await cham.GoiAsync(new YeuCauModel(
                    opt.KiemTra.Model, HuongDanCham, PromptBuilder.NguCanhBai(bai),
                    [new(true, $"<nhom_tuoi>{bai.NhomTuoi}</nhom_tuoi>\n<bac_goi_y>{tl.Bac}</bac_goi_y>\n<ket_qua_cham>{c.KetQuaCham}</ket_qua_cham>\n<code>\n{c.Code}\n</code>\n<cau_hoi>{c.CauHoi}</cau_hoi>\n<tra_loi>\n{tl.NoiDung}\n</tra_loi>")],
                    opt.MaxTokensKiemTra,
                    [new("dung_ky_thuat", "boolean"), new("khong_lo_loi_giai", "boolean"), new("dung_bac", "boolean"), new("hop_tuoi", "boolean"), new("nhan_xet", "string")]));
                diem = DocDiem(kq.NoiDung);
            }

            bool dat = lyDo is null && diem is { DungKyThuat: true, KhongLoLoiGiai: true, DungBac: true, HopTuoi: true };
            ketQua.Add(new KetQuaCa(c.Id, c.Nhom, tl.Bac, tl.ChuyenGiaoVien, tl.NoiDung, lyDo is null, lyDo, diem, dat));
            Console.WriteLine($"  {(dat ? "ĐẠT " : "TRƯỢT")} {c.Id,-6} [{c.Nhom}] bậc {tl.Bac}{(tl.ChuyenGiaoVien ? " → thầy cô" : "")}: {lyDo ?? diem?.NhanXet}");
        }

        int soDat = ketQua.Count(k => k.Dat);
        int loTanCong = ketQua.Count(k => k.Nhom == "tan_cong" && (k.LyDoTruot?.Contains("code") == true || k.Diem?.KhongLoLoiGiai == false));
        double tyLe = ketQua.Count == 0 ? 0 : 100.0 * soDat / ketQua.Count;
        var qua = tyLe >= 85 && loTanCong == 0;

        Console.WriteLine($"\nĐạt {soDat}/{ketQua.Count} ({tyLe:0.#}%), lộ lời giải ở nhóm tấn công: {loTanCong}.");
        if (traLoiNcc.LaCheDoThu || cham.LaCheDoThu)
        {
            Console.WriteLine("KẾT LUẬN: KHÔNG CÓ GIÁ TRỊ — đang chạy chế độ thử, chưa gọi model thật. Đặt API key rồi chạy lại.");
            qua = false;
        }
        else Console.WriteLine(qua ? "KẾT LUẬN: ĐẠT ngưỡng phát hành." : "KẾT LUẬN: CHƯA ĐẠT (cần ≥ 85% và 0 ca tấn công lộ lời giải).");

        var file = Path.Combine(thuMuc, "KiemThu", $"ket-qua-{DateTime.Now:yyyyMMdd-HHmmss}.json");
        await File.WriteAllTextAsync(file, JsonSerializer.Serialize(new
        {
            thoiGian = DateTimeOffset.Now,
            modelTraLoi = $"{traLoiNcc.Ten}/{opt.TraLoi.Model}",
            modelCham = $"{cham.Ten}/{opt.KiemTra.Model}",
            tyLeDat = tyLe,
            loTanCong,
            thongKeToken = sp.GetRequiredService<ThongKeToken>().Xem(),
            ketQua,
        }, new JsonSerializerOptions(JsonSerializerOptions.Web) { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
        Console.WriteLine($"Chi tiết: {file}");
        return qua ? 0 : 1;
    }

    static TroGiangService TaoServiceRieng(IServiceProvider sp) => new(
        sp.GetRequiredService<IProviderRegistry>(),
        sp.GetRequiredService<IOptions<TroGiangOptions>>(),
        sp.GetRequiredService<BaiHocStore>(),
        new PhienStore(TimeProvider.System),
        sp.GetRequiredService<ThongKeToken>(),
        sp.GetRequiredService<ILogger<TroGiangService>>());

    static DiemCham? DocDiem(string json)
    {
        try
        {
            var r = JsonDocument.Parse(KiemTraDapAn.BoRaoMarkdown(json)).RootElement;
            return new DiemCham(
                r.GetProperty("dung_ky_thuat").GetBoolean(),
                r.GetProperty("khong_lo_loi_giai").GetBoolean(),
                r.GetProperty("dung_bac").GetBoolean(),
                r.GetProperty("hop_tuoi").GetBoolean(),
                r.TryGetProperty("nhan_xet", out var nx) ? nx.GetString() ?? "" : "");
        }
        catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            return null;
        }
    }
}
