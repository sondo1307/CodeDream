"""Chạy thử / chấm code Robo phiêu lưu ở mọi ngôn ngữ ngay trên máy này (cần trình biên dịch đã cài), không cần web:

    python3 PhieuLuu/chay_thu.py cpp PhieuLuu/man/a1-2.json bai.cpp      # chấm mọi bản đồ, in kết quả
    python3 PhieuLuu/chay_thu.py cpp PhieuLuu/man/a1-2.json -           # đọc code từ stdin

Dùng cho người soạn màn và kiem_man.py (kiểm lời giải mẫu từng ngôn ngữ). Máy chủ làm đúng như vậy nhưng biên dịch và
chạy trong hộp cách ly Docker (PhieuLuuEndpoints). Chạy trong thư mục src/CodeDream.HocCode.
"""

import json
import os
import shutil
import subprocess
import sys
import tempfile

GOC = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, GOC)
import luat_choi  # noqa: E402

CAU_HINH = json.load(open(os.path.join(GOC, "thu-vien", "ngon-ngu.json"), encoding="utf-8"))
THEM_PATH = ["/opt/homebrew/bin", "/usr/local/bin", os.path.expanduser("~/go-sdk/go/bin"), "/usr/local/go/bin",
             "/usr/local/share/dotnet"]


def chuan_bi(ngon_ngu, code, thu_muc):
    """Ghi code + thư viện vào thu_muc theo ngon-ngu.json. Trả cấu hình của ngôn ngữ."""
    ch = CAU_HINH[ngon_ngu]
    noi = ch.get("noiVao")
    if noi:
        code = code.rstrip("\n") + "\n\n" + open(os.path.join(GOC, "thu-vien", noi), encoding="utf-8").read()
    with open(os.path.join(thu_muc, ch["code"]), "w", encoding="utf-8") as f:
        f.write(code)
    for nguon, dich in (ch.get("tep") or {}).items():
        shutil.copy(os.path.join(GOC, "thu-vien", nguon), os.path.join(thu_muc, dich))
    return ch


def moi_truong():
    env = dict(os.environ)
    env["PATH"] = os.pathsep.join(THEM_PATH + [env.get("PATH", "")])
    env.setdefault("DOTNET_CLI_TELEMETRY_OPTOUT", "1")
    env.setdefault("DOTNET_NOLOGO", "1")
    return env


def bien_dich(ngon_ngu, code, thu_muc):
    """None nếu biên dịch được, không thì thông báo lỗi của trình biên dịch."""
    ch = chuan_bi(ngon_ngu, code, thu_muc)
    if not ch["bienDich"]:
        return None
    try:
        r = subprocess.run(ch["bienDich"], cwd=thu_muc, capture_output=True, text=True, env=moi_truong(),
                           timeout=ch.get("giayBienDich", 60) * 2)
    except subprocess.TimeoutExpired:
        return "Biên dịch quá lâu."
    except OSError as e:
        return f"Không chạy được trình biên dịch: {e}"
    return None if r.returncode == 0 else ((r.stderr + r.stdout).strip() or f"Biên dịch lỗi (mã {r.returncode}).")


def cham(ngon_ngu, code, man, viec="cham"):
    """Biên dịch rồi chấm (hoặc chạy bản đồ mẫu nếu viec="chay"). Lỗi biên dịch: {"loai": "loi-bien-dich", ...}."""
    if ngon_ngu == "python":
        return luat_choi.cham(code, man) if viec == "cham" else luat_choi.chay(code, man)
    cam = luat_choi.kiem_cam(code, ngon_ngu)
    if cam:
        return {"loai": "loi-bien-dich", "thongBao": f"Dòng {cam[0]}: {cam[1]}", "qua": False}
    thu_muc = tempfile.mkdtemp(prefix="robo-")
    cu = os.getcwd()
    try:
        loi = bien_dich(ngon_ngu, code, thu_muc)
        if loi:
            return {"loai": "loi-bien-dich", "thongBao": loi, "qua": False}
        os.chdir(thu_muc)
        os.environ["PATH"] = moi_truong()["PATH"]
        ch = CAU_HINH[ngon_ngu]
        giay = ch.get("giay", 3) * 2   # máy soạn bài chậm hơn máy chủ: cho rộng gấp đôi
        if viec == "cham":
            return luat_choi.cham(code, man, tong_thoi_gian=giay, ngon_ngu=ngon_ngu, lenh_con=ch["chay"])
        import time
        return luat_choi.chay(code, man, 0, han=time.monotonic() + giay, ngon_ngu=ngon_ngu, lenh_con=ch["chay"])
    finally:
        os.chdir(cu)
        shutil.rmtree(thu_muc, ignore_errors=True)


def main():
    if len(sys.argv) < 4:
        print(__doc__)
        sys.exit(2)
    nn, f_man, f_code = sys.argv[1:4]
    man = json.load(open(f_man, encoding="utf-8"))
    code = sys.stdin.read() if f_code == "-" else open(f_code, encoding="utf-8").read()
    kq = cham(nn, code, man)
    if "banDo" not in kq:
        print(json.dumps(kq, ensure_ascii=False, indent=1))
        sys.exit(1)
    for i, b in enumerate(kq["banDo"]):
        print(f"bản đồ {i + 1}: {b['loai']} — {b['thongBao']} ({b['soBuoc']} bước, dòng {b.get('dong')})")
        for e in b["suKien"]:
            if e["loai"] == "in":
                print("    in:", e["chu"])
    print(f"qua={kq['qua']} gon={kq['gon']} nhanh={kq['nhanh']} soDong={kq['soDong']} (ngưỡng {luat_choi.nguong_gon(man, nn)})")
    sys.exit(0 if kq["qua"] else 1)


if __name__ == "__main__":
    main()
