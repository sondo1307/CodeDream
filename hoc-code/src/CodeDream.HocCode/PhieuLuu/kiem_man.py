"""Kiểm màn chơi Robo phiêu lưu trước khi đưa lên (chạy nhanh, không cần dotnet):

    python3 PhieuLuu/kiem_man.py                  # mọi màn trong PhieuLuu/man, mọi ngôn ngữ
    python3 PhieuLuu/kiem_man.py PhieuLuu/man/a1-2.json ...
    python3 PhieuLuu/kiem_man.py --ngon-ngu cpp,java [file…]   # chỉ kiểm phần của các ngôn ngữ đó ("python": phần gốc của màn)
    python3 PhieuLuu/kiem_man.py --tam THU_MUC --ngon-ngu cpp  # lấy phần ngôn ngữ từ THU_MUC/cpp/<id>.json (bản nháp)

Chạy trong thư mục src/CodeDream.HocCode. In "OK" hoặc danh sách lỗi của từng màn; có lỗi thì thoát mã 1.
Test C# (PhieuLuuTests) kiểm lại đúng những điều này.

Một màn đạt khi:
- đủ trường, mọi bản đồ hợp lệ;
- lời giải mẫu được đủ 3 sao, và các ngưỡng sao "vừa khít" lời giải mẫu (sao.gon = số dòng lời giải,
  buocToiDa = số bước lời giải trên từng bản đồ), để sao Gọn/Nhanh có ý nghĩa;
- code mẫu chưa qua màn;
- có từ 3 bản đồ (trừ 2 màn đầu chỉ có 1 bản đồ) và chép cứng các bước lời giải đi trên bản đồ mẫu thì trượt;
- gợi ý không chép gần hết lời giải (một gợi ý chứa từ 75% số dòng khác nhau của lời giải trở lên là lộ đáp án);
- mỗi ngôn ngữ khác Python trong "theoNgonNgu" (cpp, c, java, javascript, csharp, go: cần trình biên dịch trên máy):
  có codeMau, loiGiaiMau, goiY; lời giải mẫu biên dịch được, đủ 3 sao, không phạm khoá cú pháp của màn,
  theoNgonNgu.<nn>.gon = số câu lệnh lời giải đó; code mẫu biên dịch được mà chưa qua màn; gợi ý không lộ lời giải;
- màn nằm trong lộ trình (Data/phieu-luu.json) thì lệnh, cú pháp đúng bộ của chương: cú pháp = những gì chương đã dạy
  (theo khaiNiemChuaDay của chương), lệnh = 7 lệnh cơ bản trước chương Rẽ nhánh, đủ 12 lệnh từ chương Rẽ nhánh.
"""

import glob
import json
import os
import sys

GOC = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, GOC)
import luat_choi  # noqa: E402

LENH_CO_BAN = ["di_len", "di_xuong", "di_trai", "di_phai", "nhat", "doc_bang", "mo_cua"]
LENH_DU = list(luat_choi.LENH_CO_BAN)
LENH_KIEU_CHOI = set(luat_choi.LENH) - set(LENH_DU)   # lệnh của kiểu chơi thêm: màn nào dùng thì thêm
MAN_MOT_BAN_DO = {"ve-dich", "hanh-lang-da-quy"}   # màn nhập môn: 1 bản đồ là đủ
CHUA_DAY = {"câu lệnh if": ["if"], "câu lệnh if/else": ["if"], "vòng lặp for/while": ["for", "while"],
            "hàm tự viết (def)": ["def"], "hàm tự viết": ["def"]}


def bo_chuong():
    """id màn → (id chương, cú pháp chương đã dạy, lệnh của chương) theo lộ trình."""
    data = os.path.join(GOC, "..", "Data")
    f = os.path.join(data, "phieu-luu.json")
    if not os.path.exists(f):
        return {}
    kq = {}
    for chuong, cho in json.load(open(f, encoding="utf-8"))["chuong"].items():
        ch = json.load(open(os.path.join(data, "chuong", chuong, "chuong.json"), encoding="utf-8"))
        chua = {t for k in ch.get("khaiNiemChuaDay", []) for t in CHUA_DAY.get(k, [])}
        cu_phap = [t for t in ["if", "for", "while", "def"] if t not in chua]
        lenh = LENH_DU if "if" in cu_phap else LENH_CO_BAN
        for c in cho:
            for m in c["man"]:
                kq[m] = (chuong, cu_phap, lenh)
    return kq


def code_chep_cung(su_kien):
    dong = []
    for e in su_kien:
        if e["loai"] == "di":
            dong.append(f"robo.di_{e['huong']}()")
        elif e["loai"] == "nhay":
            dong.append(f"robo.nhay({e['huong']!r})")
        elif e["loai"] in ("nhat", "nhat-hut"):
            dong.append("robo.nhat()")
        elif e["loai"] == "mo-cua":
            dong.append(f"robo.mo_cua({e['ma']!r})")
        elif e["loai"] == "to":
            dong.append(f"robo.to_mau({e['mau']!r})")
        elif e["loai"] in ("nhac-hop", "dat-hop", "doi", "gieo", "thu"):
            dong.append({"nhac-hop": "robo.nhac_hop()", "dat-hop": "robo.dat_hop()", "doi": "robo.doi()", "gieo": "robo.gieo()",
                         "thu": "robo.thu_hoach()"}[e["loai"]])
        elif e["loai"] in ("tuoi", "tuoi-hut"):
            dong.append("robo.tuoi()")
    return "\n".join(dong) + "\n"


def kiem(m, chuong):
    loi = []
    thieu = [k for k in ("id", "ten", "khaiNiem", "moTa", "mucTieu", "lenh", "cuPhap", "sao", "banDo", "codeMau", "goiY", "loiGiaiMau")
             if k not in m]
    if thieu:
        return [f"thiếu trường {', '.join(thieu)}"]
    try:
        for bd in m["banDo"]:
            luat_choi.TheGioi(bd, m)
    except ValueError as e:
        return [f"bản đồ sai: {e}"]
    loi_giai = m["loiGiaiMau"]
    kq = luat_choi.cham(loi_giai, m)
    if not (kq["qua"] and kq["gon"] and kq["nhanh"]):
        loi.append("lời giải mẫu chưa đủ 3 sao: " + "; ".join(
            f"bản đồ {i + 1}: {b['loai']} ({b['thongBao']}) {b['soBuoc']}/{m['banDo'][i].get('buocToiDa')} bước"
            for i, b in enumerate(kq["banDo"])) + f"; {kq['soDong']}/{m['sao'].get('gon')} dòng")
    else:
        if m["sao"].get("gon") != kq["soDong"]:
            loi.append(f"sao.gon nên bằng số dòng lời giải mẫu ({kq['soDong']}), đang là {m['sao'].get('gon')}")
        for i, (b, bd) in enumerate(zip(kq["banDo"], m["banDo"])):
            if bd.get("buocToiDa") != b["soBuoc"]:
                loi.append(f"bản đồ {i + 1}: buocToiDa nên bằng số bước lời giải mẫu ({b['soBuoc']}), đang là {bd.get('buocToiDa')}")
    if luat_choi.cham(m["codeMau"], m)["qua"]:
        loi.append("code mẫu đã qua màn")
    if len(m["banDo"]) < 3 and m["id"] not in MAN_MOT_BAN_DO:
        loi.append(f"cần ít nhất 3 bản đồ (1 mẫu + 2 ẩn), đang có {len(m['banDo'])}")
    if len(m["banDo"]) > 1:
        cung = code_chep_cung(luat_choi.chay(loi_giai, m, 0)["suKien"])
        if luat_choi.cham(cung, m)["qua"]:
            loi.append("chép cứng đường đi của bản đồ mẫu mà vẫn qua màn: bản đồ ẩn phải khác đủ để buộc dùng biến/điều kiện/vòng lặp")
    loi += lo_loi_giai(loi_giai, m["goiY"])
    if len(m["goiY"]) < 2:
        loi.append("cần ít nhất 2 gợi ý")
    if chuong:
        ten_chuong, cu_phap, lenh = chuong
        if sorted(m["cuPhap"]) != sorted(cu_phap):
            loi.append(f"cuPhap phải đúng bộ chương {ten_chuong}: {cu_phap}, đang là {m['cuPhap']}")
        co_ban = [x for x in m["lenh"] if x not in LENH_KIEU_CHOI]
        if m["id"] != "ve-dich" and sorted(co_ban) != sorted(lenh):
            loi.append(f"lenh (ngoài lệnh kiểu chơi) phải đúng bộ chương {ten_chuong}: {lenh}")
    return loi


def lo_loi_giai(loi_giai, goi_y, ten="gợi ý"):
    """Gợi ý chứa từ 75% số dòng khác nhau (dài từ 6 ký tự, bỏ dòng chỉ có ngoặc/khai báo) của lời giải là lộ đáp án."""
    bo = {"{", "}", "};", "int main() {", "int main(void) {", "return 0;", "using namespace std;", "#include <iostream>",
          "#include <bits/stdc++.h>", "public class Main {", "func main() {", "package main"}
    dong_giai = sorted({d.strip() for d in loi_giai.splitlines() if len(d.strip()) >= 6 and d.strip() not in bo
                        and not d.strip().startswith(("#include", "import ", "using ", "static Robo", "var robo", "public static void main"))})
    loi = []
    for i, g in enumerate(goi_y):
        lo = [d for d in dong_giai if d in g]
        if dong_giai and len(lo) * 4 >= len(dong_giai) * 3:
            loi.append(f"{ten} {i + 1} chứa {len(lo)}/{len(dong_giai)} dòng lời giải (gần như cả lời giải): {lo}")
    return loi


tam_dang_dung = [False]   # đang kiểm bản nháp (--tam): chưa cần trường gon


def kiem_ngon_ngu(m, nn, phan):
    """Kiểm phần của một ngôn ngữ khác Python (phan = theoNgonNgu[nn]). Trả (lỗi, số câu lệnh lời giải hoặc None)."""
    import chay_thu
    thieu = [k for k in ("codeMau", "loiGiaiMau", "goiY") if not phan.get(k)]
    if thieu:
        return [f"{nn}: thiếu {', '.join(thieu)}"], None
    loi = []
    so = luat_choi.phan_tich(phan["loiGiaiMau"], nn)[0]
    # Chấm với ngưỡng Gọn của chính ngôn ngữ này (bản nháp chưa có "gon" thì lấy số câu lệnh lời giải).
    m = dict(m, theoNgonNgu={**(m.get("theoNgonNgu") or {}), nn: {**phan, "gon": phan.get("gon", so)}})
    kq = chay_thu.cham(nn, phan["loiGiaiMau"], m)
    if kq.get("loai") == "loi-bien-dich":
        return [f"{nn}: lời giải mẫu lỗi biên dịch:\n{kq['thongBao'][:1500]}"], None
    vp = luat_choi._kiem_truoc_khac(phan["loiGiaiMau"], m, nn)
    if vp:
        loi.append(f"{nn}: lời giải mẫu phạm khoá cú pháp: dòng {vp['dong']}: {vp['thongBao']}")
    if not (kq["qua"] and kq["nhanh"] and kq["gon"]):
        loi.append(f"{nn}: lời giải mẫu chưa đủ 3 sao: " + "; ".join(
            f"bản đồ {i + 1}: {b['loai']} ({b['thongBao']}) {b['soBuoc']}/{m['banDo'][i].get('buocToiDa')} bước, dòng {b.get('dong')}"
            for i, b in enumerate(kq["banDo"])) + f"; {so}/{m['theoNgonNgu'][nn]['gon']} câu lệnh")
    if "gon" not in phan and not tam_dang_dung[0]:
        loi.append(f"{nn}: thiếu theoNgonNgu.{nn}.gon (= {so}, số câu lệnh lời giải mẫu)")
    if "gon" in phan and phan["gon"] != so:
        loi.append(f"{nn}: theoNgonNgu.{nn}.gon nên bằng số câu lệnh lời giải mẫu ({so}), đang là {phan['gon']}")
    km = chay_thu.cham(nn, phan["codeMau"], m)
    if km.get("loai") == "loi-bien-dich":
        loi.append(f"{nn}: code mẫu lỗi biên dịch (em mở màn ra phải chạy được ngay):\n{km['thongBao'][:800]}")
    elif km["qua"]:
        loi.append(f"{nn}: code mẫu đã qua màn")
    loi += [f"{nn}: {x}" for x in lo_loi_giai(phan["loiGiaiMau"], phan["goiY"])]
    if len(phan["goiY"]) < 2:
        loi.append(f"{nn}: cần ít nhất 2 gợi ý")
    return loi, so


def main():
    args = sys.argv[1:]
    chi_nn, tam = None, None
    while args and args[0].startswith("--"):
        k = args.pop(0)
        if k == "--ngon-ngu":
            chi_nn = args.pop(0).split(",")
        elif k == "--tam":
            tam = args.pop(0)
            tam_dang_dung[0] = True
    files = args or sorted(glob.glob(os.path.join(GOC, "man", "*.json")))
    chuong = bo_chuong()
    co_loi = False
    for f in files:
        m = json.load(open(f, encoding="utf-8"))
        theo = dict(m.get("theoNgonNgu") or {})
        if tam:
            for nn in (chi_nn or luat_choi.NGON_NGU_KHAC):
                ft = os.path.join(tam, nn, m["id"] + ".json")
                if os.path.exists(ft):
                    theo[nn] = json.load(open(ft, encoding="utf-8"))
        loi = [] if chi_nn and "python" not in chi_nn else kiem(m, chuong.get(m.get("id")))
        for nn in [x for x in (chi_nn or luat_choi.NGON_NGU_KHAC) if x != "python"]:
            if nn not in theo:
                loi.append(f"{nn}: chưa có phần của ngôn ngữ này")
                continue
            l, so = kiem_ngon_ngu(m, nn, theo[nn])
            loi += l
            if so is not None and chi_nn:
                print(f"    {nn}: lời giải {so} câu lệnh")
        print(f"{'OK ' if not loi else 'LỖI'} {os.path.basename(f)}" + ("" if chuong.get(m.get("id")) else " (chưa nằm trong lộ trình)"))
        for l in loi:
            print("    -", l)
        co_loi |= bool(loi)
    sys.exit(1 if co_loi else 0)


if __name__ == "__main__":
    main()
