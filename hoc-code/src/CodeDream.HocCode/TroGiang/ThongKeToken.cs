using System.Collections.Concurrent;
using CodeDream.HocCode.AI;

namespace CodeDream.HocCode.TroGiang;

/// <summary>Đếm token theo nhà cung cấp/model để biết tiền đang tốn ở đâu.</summary>
public sealed class ThongKeToken
{
    public sealed class Dong
    {
        public long SoLanGoi, TokenVao, TokenRa, TokenDocCache;
    }

    readonly ConcurrentDictionary<string, Dong> _dong = new();
    long _cauTraLoiTuBoNho, _chuyenGiaoVien, _vietLai, _goiYSoanSan, _chanBamLienTuc;

    public void Ghi(string vaiTro, string nhaCungCap, string model, KetQuaModel kq)
    {
        var d = _dong.GetOrAdd($"{vaiTro} · {nhaCungCap} · {model}", _ => new Dong());
        Interlocked.Increment(ref d.SoLanGoi);
        Interlocked.Add(ref d.TokenVao, kq.TokenVao);
        Interlocked.Add(ref d.TokenRa, kq.TokenRa);
        Interlocked.Add(ref d.TokenDocCache, kq.TokenDocCache);
    }

    public void TuBoNho() => Interlocked.Increment(ref _cauTraLoiTuBoNho);
    public void ChuyenGiaoVien() => Interlocked.Increment(ref _chuyenGiaoVien);
    public void VietLai() => Interlocked.Increment(ref _vietLai);
    public void GoiYSoanSan() => Interlocked.Increment(ref _goiYSoanSan);
    public void ChanBamLienTuc() => Interlocked.Increment(ref _chanBamLienTuc);

    public object Xem() => new
    {
        theoModel = _dong.Select(kv => new
        {
            ten = kv.Key,
            soLanGoi = kv.Value.SoLanGoi,
            tokenVao = kv.Value.TokenVao,
            tokenRa = kv.Value.TokenRa,
            tokenDocCache = kv.Value.TokenDocCache,
            tyLeCache = kv.Value.TokenVao == 0 ? 0 : Math.Round(100.0 * kv.Value.TokenDocCache / kv.Value.TokenVao, 1),
        }),
        cauTraLoiTuBoNho = _cauTraLoiTuBoNho,
        goiYSoanSan = _goiYSoanSan,
        chanBamLienTuc = _chanBamLienTuc,
        soLanVietLai = _vietLai,
        soLanChuyenGiaoVien = _chuyenGiaoVien,
    };
}
