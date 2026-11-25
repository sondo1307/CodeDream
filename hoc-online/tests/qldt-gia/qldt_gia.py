#!/usr/bin/env python3
"""QLĐT giả để thử hoc-online từ đầu đến cuối (chỉ dùng thư viện chuẩn).

    python3 qldt_gia.py [cổng] [--buoi-sau-giay 600] [--thoi-luong 240]     # cổng mặc định 18080

Phục vụ /api/v1/auth/login và /api/v1/tich-hop/hoc-code/{hoc-sinh/{id}, nguoi-day/{id}/lop,
lop/{id}/buoi, buoi/{id}/diem-danh, buoi/{id}/diem-danh-online, buoi/{id}/gv-vao-lop} với hình dạng JSON giống qldt/src/CodeDream.Api
(snake_case, bọc {success, data}); luật ghi điểm danh online là bản Python của DiemDanhOnline.QuyetDinh
(hoc-online/docs/thiet-ke.md mục 13). API chỉ để thử ở /api/v1/_thu/* (mục 20.1).
Khoá tích hợp (header X-Tich-Hop-Key): "khoa-gia".
"""
import argparse
import json
import re
import sys
import threading
import uuid
from datetime import datetime, timedelta, timezone
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import parse_qs, urlparse

KHOA = "khoa-gia"
MAT_KHAU = "matkhau1"
VN = timezone(timedelta(hours=7))

GV1 = "10000000-0000-0000-0000-000000000001"
ADMIN1 = "10000000-0000-0000-0000-000000000002"
PH1 = "10000000-0000-0000-0000-000000000003"  # phụ huynh: không vào được lớp online
GV2 = "10000000-0000-0000-0000-000000000004"  # giáo viên không phụ trách lớp nào (dạy thay)
HS_USER = {f"hs{i}": f"20000000-0000-0000-0000-00000000000{i}" for i in (1, 2, 3)}
HOC_VIEN = {
    "hs1": {"id": "30000000-0000-0000-0000-000000000001", "ho_ten": "Trần Bé An", "truong": "THCS Nguyễn Du"},
    "hs2": {"id": "30000000-0000-0000-0000-000000000002", "ho_ten": "Lê Minh Bình", "truong": None},
    "hs3": {"id": "30000000-0000-0000-0000-000000000003", "ho_ten": "Phạm Thu Chi", "truong": "THCS Lê Lợi"},
}

NGUOI = {
    "gv1": {"id": GV1, "ho_ten": "Nguyễn Văn Giáo", "vai_tros": [{"ma": "giao_vien", "ten": "Giáo viên"}]},
    "gv2": {"id": GV2, "ho_ten": "Đỗ Văn Thay", "vai_tros": [{"ma": "giao_vien", "ten": "Giáo viên"}]},
    "admin1": {"id": ADMIN1, "ho_ten": "Quản Trị Viên", "vai_tros": [{"ma": "admin", "ten": "Quản trị"}]},
    "ph1": {"id": PH1, "ho_ten": "Phụ Huynh", "vai_tros": [{"ma": "phu_huynh", "ten": "Phụ huynh"}]},
}
for tk, uid in HS_USER.items():
    NGUOI[tk] = {"id": uid, "ho_ten": f"Tài khoản {tk}", "vai_tros": [{"ma": "hoc_sinh", "ten": "Học sinh"}]}
NGUOI_THEO_ID = {u["id"]: u for u in NGUOI.values()}

GIAO_VIEN = {"id": GV1, "ho_ten": "Nguyễn Văn Giáo"}
LOP_ONLINE = {
    "id": "40000000-0000-0000-0000-000000000001", "ten": "Python tối T3", "ma_lop": "PY-T3",
    "trang_thai": "dang_hoc", "khoa_hoc": "Python cơ bản", "giao_vien": GIAO_VIEN,
    "tro_giang": None, "quan_ly": None, "hinh_thuc": "online",
}
LOP_OFFLINE = {
    "id": "40000000-0000-0000-0000-000000000002", "ten": "Scratch sáng T7", "ma_lop": "SC-T7",
    "trang_thai": "dang_hoc", "khoa_hoc": "Scratch", "giao_vien": GIAO_VIEN,
    "tro_giang": None, "quan_ly": None, "hinh_thuc": "offline",
}
CAC_LOP = {l["id"]: l for l in (LOP_ONLINE, LOP_OFFLINE)}
GHI_DANH = {LOP_ONLINE["id"]: ["hs1", "hs2", "hs3"], LOP_OFFLINE["id"]: ["hs1"]}

GHI_CHU = {
    "co_mat": "Có mặt (lớp online)",
    "vang": "Không vào lớp (lớp online)",
    "co_phep": "Có phép (lớp online)",
}
MUON_RE = re.compile(r"^Muộn \d+ phút \(lớp online\)$")
TRANG_THAI_YC = {"co_mat", "tre", "co_phep", "bo_co_phep"}

# ---------- Trạng thái (giữ khoá KHOA_DL khi đọc / sửa) ----------
KHOA_DL = threading.RLock()
CAU_HINH = {"buoi_sau_giay": 600, "thoi_luong": 240}
BUOI = {}        # buoi_id -> {id, lop_id, ngay_gio(datetime +07), thoi_luong, trang_thai, tinh_trang, link_hoc, giao_vien_thay}
DIEM_DANH = {}   # (buoi_id, hoc_vien_id) -> {trang_thai, gio_vao, ghi_chu, updated_at}
DON = {}         # (buoi_id, hoc_vien_id) -> trang_thai
BAO_VANG = {}    # buoi_id -> {hoc_vien_id: so_lan}
SO_LAN_GHI = {}  # buoi_id -> số yêu cầu A3 có đổi ít nhất một dòng
TONG_GHI = {}    # lop_id -> số yêu cầu A3 (diem-danh-online) đã nhận, kể cả bị từ chối (chế độ thử: không được tăng)
LOI = {}         # "diem-danh-online" | "buoi" | "gv-vao-lop" -> [so_lan, ma]
# (v5) Giờ vào lớp của người dạy (A6, thiet-ke.md mục 36 / qldt/docs/tru-luong-gv.md §4).
GV_VAO = {}      # (buoi_id, nguoi_dung_id) -> {gio_vao(datetime), phut_muon, vai_tro}
SO_LAN_GOI_GV = {}   # buoi_id -> số yêu cầu A6 đã nhận (kể cả lỗi giả / bị từ chối)
SO_LAN_DOI_GV = {}   # buoi_id -> số yêu cầu A6 có ghi / sửa ít nhất một dòng
# Mức trừ cài sẵn (chỉ để thử hình dạng JSON): (từ phút, đến phút | None = trở lên, số tiền).
MUC_TRU = [(1, 5, 20000), (6, None, 50000)]


def bay_gio():
    return datetime.now(VN)


def iso(d):
    # Như QLĐT thật (System.Text.Json): phần lẻ của giây dài ngắn tuỳ giá trị, không có khi tròn giây.
    return None if d is None else d.astimezone(VN).isoformat()


# Giống DiemDanhOnline.DocGio của QLĐT thật.
MAU_GIO = re.compile(r"^[0-9]{4}-[0-9]{2}-[0-9]{2}T[0-9]{2}:[0-9]{2}(:[0-9]{2}(\.[0-9]+)?)?(Z|[+-][0-9]{2}:[0-9]{2})$")


def doc_gio(s):
    """ISO bắt buộc có độ lệch (… +07:00 hoặc …Z); sai → None. "+" bị giải mã thành dấu cách (query string) vẫn nhận."""
    if not isinstance(s, str) or not s.strip():
        return None
    s = s.strip()
    if len(s) > 6 and s[-6] == " ":
        s = s[:-6] + "+" + s[-5:]
    if not MAU_GIO.match(s):
        return None
    m = re.match(r"^(.*?)(\.([0-9]+))?(Z|[+-][0-9]{2}:[0-9]{2})$", s)
    goc = m.group(1) + ("." + (m.group(3) + "000000")[:6] if m.group(3) else "") + ("+00:00" if m.group(4) == "Z" else m.group(4))
    try:
        return datetime.fromisoformat(goc)
    except ValueError:
        return None


def la_guid(s):
    try:
        uuid.UUID(str(s))
        return True
    except ValueError:
        return False


def dat_lai():
    with KHOA_DL:
        BUOI.clear(); DIEM_DANH.clear(); DON.clear(); BAO_VANG.clear(); SO_LAN_GHI.clear(); TONG_GHI.clear(); LOI.clear()
        GV_VAO.clear(); SO_LAN_GOI_GV.clear(); SO_LAN_DOI_GV.clear()
        now = bay_gio()
        for lop in CAC_LOP.values():
            if lop["hinh_thuc"] != "online":
                continue
            bid = str(uuid.uuid4())
            BUOI[bid] = tao_buoi(bid, lop["id"], now + timedelta(seconds=CAU_HINH["buoi_sau_giay"]), CAU_HINH["thoi_luong"])


def tao_buoi(bid, lop_id, ngay_gio, thoi_luong, trang_thai="theo_ke_hoach", giao_vien_thay=None):
    return {"id": bid, "lop_id": lop_id, "ngay_gio": ngay_gio, "thoi_luong": thoi_luong, "trang_thai": trang_thai,
            "tinh_trang": "hoc_theo_lich", "link_hoc": f"http://localhost:3391/lop/{lop_id}", "giao_vien_thay": giao_vien_thay}


def ket_thuc_cua(b):
    return b["ngay_gio"] + timedelta(minutes=b["thoi_luong"] or 90)


def nguoi_tom_tat(uid):
    u = NGUOI_THEO_ID.get(uid)
    return None if u is None else {"id": u["id"], "ho_ten": u["ho_ten"]}


def buoi_json(b, co_lop_id=False):
    lop = CAC_LOP[b["lop_id"]]
    gvt = nguoi_tom_tat(b["giao_vien_thay"]) if b["giao_vien_thay"] else None
    nguoi_day = [gvt] if gvt else [lop["giao_vien"]] if lop["giao_vien"] else []
    j = {"id": b["id"], "ngay_gio": iso(b["ngay_gio"]), "thoi_luong": b["thoi_luong"] or 90,
         "ket_thuc": iso(ket_thuc_cua(b)), "trang_thai": b["trang_thai"], "tinh_trang": b["tinh_trang"],
         "dien_ra": b["trang_thai"] != "huy", "link_hoc": b["link_hoc"], "giao_vien_thay": gvt, "nguoi_day": nguoi_day}
    if co_lop_id:
        j["lop_id"] = b["lop_id"]
    return j


def hoc_vien_cua_lop(lop):
    return [{**HOC_VIEN[tk], "user_id": HS_USER[tk], "ngay_sinh": "2014-01-01",
             "tai_khoan_hoc_code": tk, "mat_khau_hoc_code": "khong-duoc-lo-ra"} for tk in GHI_DANH[lop["id"]]]


def hoc_vien_dang_hoc(lop_id):
    return sorted(({"id": HOC_VIEN[tk]["id"], "ho_ten": HOC_VIEN[tk]["ho_ten"]} for tk in GHI_DANH.get(lop_id, [])),
                  key=lambda h: h["ho_ten"])


# ---------- Luật ghi điểm danh online (bản Python của DiemDanhOnline, mục 13 A3) ----------

def la_cua_lop_online(trang_thai, ghi_chu):
    if trang_thai == "tre":
        return bool(MUON_RE.match(ghi_chu or ""))
    return GHI_CHU.get(trang_thai) == (ghi_chu or None)


def quyet_dinh(yeu_cau, gio_vao, h):
    """Một dòng: yêu cầu + dòng đang có (None = chưa có) → (ket_qua, ly_do); ket_qua: ghi | xoa | giu_nguyen."""
    if h is None:
        return ("giu_nguyen", None) if yeu_cau == "bo_co_phep" else ("ghi", None)
    if not la_cua_lop_online(h["trang_thai"], h["ghi_chu"]):
        return "giu_nguyen", "nguoi_da_ghi"
    tt = h["trang_thai"]
    if yeu_cau in ("co_mat", "tre"):
        if tt in ("vang", "co_phep"):
            return "ghi", None
        if h["gio_vao"] is None or (h["gio_vao"] - gio_vao).total_seconds() >= 1:
            return "ghi", None
        return "giu_nguyen", "som_hon_da_co"
    if yeu_cau == "co_phep":
        if tt == "vang":
            return "ghi", None
        if tt == "co_phep":
            return "giu_nguyen", None
        return "giu_nguyen", "da_vao_lop"
    # bo_co_phep
    return ("xoa", None) if tt == "co_phep" else ("giu_nguyen", None)


def phut_muon(gio_vao, ngay_gio):
    return int((gio_vao - ngay_gio).total_seconds() // 60)


def ghi_chu_cho(trang_thai, gio_vao, ngay_gio):
    return f"Muộn {phut_muon(gio_vao, ngay_gio)} phút (lớp online)" if trang_thai == "tre" else GHI_CHU[trang_thai]


def dong_json(hv_id, d):
    return {"hoc_vien_id": hv_id, "trang_thai": d["trang_thai"], "gio_vao": iso(d["gio_vao"]), "ghi_chu": d["ghi_chu"],
            "tu_lop_online": la_cua_lop_online(d["trang_thai"], d["ghi_chu"]), "updated_at": iso(d["updated_at"])}


def diem_danh_cua(buoi_id):
    # QLĐT thật: theo created_at (ở đây: thứ tự thêm dòng).
    return [dong_json(hv, d) for (b, hv), d in DIEM_DANH.items() if b == buoi_id]


def ghi_diem_danh_online(b, body):
    """Trả (mã HTTP, thân)."""
    # Lời lỗi giống hệt DiemDanhService.DiemDanhOnlineBuoi của QLĐT thật.
    sai = "Dữ liệu điểm danh online không hợp lệ: "
    items = body.get("items") or []
    ket_thuc = body.get("ket_thuc") is True
    if not isinstance(items, list):
        return 400, sai + "items phải là danh sách"
    if len(items) > 500:
        return 400, sai + "tối đa 500 dòng"
    ngay_gio, kt = b["ngay_gio"], ket_thuc_cua(b)
    theo_hv = {}
    for it in items:
        if not isinstance(it, dict):
            return 400, sai + "item sai"
        hv, tt = str(it.get("hoc_vien_id") or ""), it.get("trang_thai") or ""
        if not la_guid(hv):
            return 400, sai + f'hoc_vien_id "{hv}" sai'
        hv = str(uuid.UUID(hv))
        if tt not in TRANG_THAI_YC:
            return 400, sai + f'trang_thai "{tt}" không dùng được'
        g = None
        if tt in ("co_mat", "tre"):
            if not str(it.get("gio_vao") or "").strip():
                return 400, sai + f"thiếu gio_vao ({tt})"
            g = doc_gio(it.get("gio_vao"))
            if g is None:
                return 400, sai + "gio_vao phải là ISO 8601 có độ lệch múi giờ"
            if g < ngay_gio - timedelta(minutes=120) or g > kt + timedelta(minutes=240):
                return 400, sai + "gio_vao ngoài khoảng giờ của buổi học"
            if tt == "tre" and phut_muon(g, ngay_gio) < 1:
                tt = "co_mat"  # QLĐT thật: muộn dưới 1 phút ghi co_mat (không bỏ cả yêu cầu)
        theo_hv[hv] = (tt, g)  # trùng: lấy dòng cuối (giữ vị trí lần đầu, như GroupBy của QLĐT thật)
    lop = CAC_LOP[b["lop_id"]]
    now = bay_gio()
    if b["trang_thai"] == "huy":
        return 409, "Buổi học đã hủy, không điểm danh được"
    if lop["hinh_thuc"] != "online":
        return 409, "Lớp này không học online"
    if now < ngay_gio - timedelta(minutes=120):
        return 409, "Chưa đến giờ học"
    if now > kt + timedelta(hours=48):
        return 409, "Đã quá hạn ghi điểm danh online (48 giờ sau buổi học)"
    if ket_thuc and now < ngay_gio:
        return 409, "Buổi học chưa bắt đầu, chưa chốt điểm danh được"

    dang_hoc = {h["id"] for h in hoc_vien_dang_hoc(b["lop_id"])}
    ket_qua, co_doi, moi_vang = [], False, []
    for hv, (tt, g) in theo_hv.items():
        if hv not in dang_hoc:
            ket_qua.append({"hoc_vien_id": hv, "yeu_cau": tt, "ket_qua": "bo_qua", "ly_do": "khong_thuoc_lop"})
            continue
        khoa = (b["id"], hv)
        h = DIEM_DANH.get(khoa)
        kq, ly_do = quyet_dinh(tt, g, h)
        if kq == "ghi":
            DIEM_DANH[khoa] = {"trang_thai": tt, "gio_vao": g, "ghi_chu": ghi_chu_cho(tt, g, ngay_gio), "updated_at": now}
            co_doi = True
            ket_qua.append({"hoc_vien_id": hv, "yeu_cau": tt, "ket_qua": "da_ghi", "ly_do": None})
        elif kq == "xoa":
            del DIEM_DANH[khoa]
            co_doi = True
            ket_qua.append({"hoc_vien_id": hv, "yeu_cau": tt, "ket_qua": "da_xoa", "ly_do": None})
        else:
            ket_qua.append({"hoc_vien_id": hv, "yeu_cau": tt, "ket_qua": "giu_nguyen", "ly_do": ly_do})
    if ket_thuc:
        ten = {h["id"]: h["ho_ten"] for h in hoc_vien_dang_hoc(b["lop_id"])}
        for hv in sorted(dang_hoc, key=lambda x: (ten.get(x, ""), x)):
            khoa = (b["id"], hv)
            if khoa in DIEM_DANH:
                continue
            tt = "co_phep" if DON.get(khoa) == "da_duyet" else "vang"
            DIEM_DANH[khoa] = {"trang_thai": tt, "gio_vao": None, "ghi_chu": GHI_CHU[tt], "updated_at": now}
            co_doi = True
            ket_qua.append({"hoc_vien_id": hv, "yeu_cau": "vang", "ket_qua": "da_ghi", "ly_do": None})
            if tt == "vang":
                moi_vang.append(hv)
        if b["trang_thai"] == "theo_ke_hoach":
            b["trang_thai"] = "da_day"
    for hv in moi_vang:  # BaoVang: đúng những em vừa được ghi vắng trong yêu cầu này
        bv = BAO_VANG.setdefault(b["id"], {})
        bv[hv] = bv.get(hv, 0) + 1
    if co_doi:
        SO_LAN_GHI[b["id"]] = SO_LAN_GHI.get(b["id"], 0) + 1
    return 200, {"buoi_id": b["id"], "ket_qua": ket_qua, "diem_danh": diem_danh_cua(b["id"])}


# ---------- (v5) A6: giờ vào lớp của người dạy ----------

def tim_muc_tru(phut):
    for tu, den, tien in MUC_TRU:
        if tu <= phut and (den is None or phut <= den):
            return tien
    return None


def gv_vao_json(bid, uid, ket_qua, ly_do):
    v = GV_VAO.get((bid, uid))
    if v is None:
        return {"nguoi_dung_id": uid, "ket_qua": ket_qua, "ly_do": ly_do, "gio_vao": None, "phut_muon": None,
                "vai_tro": None, "khoan_tru": None}
    tien = tim_muc_tru(v["phut_muon"]) if v["vai_tro"] == "nguoi_day" and v["phut_muon"] >= 1 else None
    return {"nguoi_dung_id": uid, "ket_qua": ket_qua, "ly_do": ly_do, "gio_vao": iso(v["gio_vao"]), "phut_muon": v["phut_muon"],
            "vai_tro": v["vai_tro"],
            # Như QLĐT thật (KhoanTruTomTat): id, so_tien (số nguyên khi tiền chẵn, vd 50000), trang_thai, ly_do_mien, tinh_vao_luong.
            "khoan_tru": None if not tien else {"id": str(uuid.uuid5(uuid.NAMESPACE_URL, f"khoan-tru/{bid}/{uid}")),
                                                "so_tien": tien, "trang_thai": "ap_dung", "ly_do_mien": None,
                                                "tinh_vao_luong": True}}


def ghi_gv_vao_lop(b, body):
    """Trả (mã HTTP, thân). Giữ giờ vào sớm nhất theo (buổi, người); gửi lại y hệt → giu_nguyen."""
    sai = "Dữ liệu giờ vào lớp không hợp lệ: "
    items = body.get("items")
    if not isinstance(items, list) or not items:
        return 400, sai + "thiếu items"
    if len(items) > 50:
        return 400, sai + "tối đa 50 dòng"
    ngay_gio, kt = b["ngay_gio"], ket_thuc_cua(b)
    now = bay_gio()
    theo_nguoi = {}
    for it in items:
        if not isinstance(it, dict):
            return 400, sai + "item sai"
        uid = str(it.get("nguoi_dung_id") or "")
        if not la_guid(uid):
            return 400, sai + f'nguoi_dung_id "{uid}" sai'
        uid = str(uuid.UUID(uid))
        if not str(it.get("gio_vao") or "").strip():
            return 400, sai + "thiếu gio_vao"
        g = doc_gio(it.get("gio_vao"))
        if g is None:
            return 400, sai + "gio_vao phải là ISO 8601 có độ lệch múi giờ"
        if g < ngay_gio - timedelta(minutes=120) or g > kt + timedelta(minutes=240):
            return 400, sai + "gio_vao ngoài khoảng giờ của buổi học"
        if g > now + timedelta(minutes=5):
            return 400, sai + "gio_vao ở tương lai"
        if uid not in theo_nguoi or g < theo_nguoi[uid]:
            theo_nguoi[uid] = g
    lop = CAC_LOP[b["lop_id"]]
    if b["trang_thai"] == "huy":
        return 409, "Buổi học đã hủy"
    if lop["hinh_thuc"] != "online":
        return 409, "Lớp này không học online"
    if now < ngay_gio - timedelta(minutes=120):
        return 409, "Chưa đến giờ học"
    if now > kt + timedelta(hours=48):
        return 409, "Đã quá hạn ghi giờ vào lớp (48 giờ sau buổi học)"
    nguoi_day = {n["id"] for n in buoi_json(b)["nguoi_day"] if n}
    ket_qua, co_doi = [], False
    for uid, g in theo_nguoi.items():
        if uid not in NGUOI_THEO_ID:
            ket_qua.append(gv_vao_json(b["id"], uid, "bo_qua", "khong_co_nguoi"))
            continue
        khoa = (b["id"], uid)
        h = GV_VAO.get(khoa)
        vai_tro = "nguoi_day" if uid in nguoi_day else "khac"
        if h is None or (h["gio_vao"] - g).total_seconds() >= 1:
            GV_VAO[khoa] = {"gio_vao": g, "phut_muon": max(0, phut_muon(g, ngay_gio)), "vai_tro": vai_tro}
            co_doi = True
            ket_qua.append(gv_vao_json(b["id"], uid, "da_ghi", None))
        else:
            h["vai_tro"] = vai_tro
            h["phut_muon"] = max(0, phut_muon(h["gio_vao"], ngay_gio))
            ket_qua.append(gv_vao_json(b["id"], uid, "giu_nguyen", "som_hon_da_co"))
    if co_doi:
        SO_LAN_DOI_GV[b["id"]] = SO_LAN_DOI_GV.get(b["id"], 0) + 1
    return 200, {"buoi_id": b["id"], "ket_qua": ket_qua}


def lop_day_thay(uid, now):
    """A4: lớp có buổi (không huỷ) trong [đầu ngày − 1 ngày, đầu ngày + 2 ngày) mà người này dạy thay → {lớp: [buổi]}."""
    dau = now.replace(hour=0, minute=0, second=0, microsecond=0)
    ids = {}
    for b in sorted(BUOI.values(), key=lambda b: b["ngay_gio"]):
        if b["trang_thai"] != "huy" and b["giao_vien_thay"] == uid and dau - timedelta(days=1) <= b["ngay_gio"] < dau + timedelta(days=2):
            ids.setdefault(b["lop_id"], []).append(b["id"])
    return ids


class MayChu(ThreadingHTTPServer):
    # Hàng đợi kết nối mặc định (5) quá nhỏ: nhiều trang cùng gọi (vào lớp, lịch, điểm danh) thì kết nối bị từ chối.
    request_queue_size = 128
    daemon_threads = True


class XuLy(BaseHTTPRequestHandler):
    def tra(self, ma, than):
        b = json.dumps(than, ensure_ascii=False).encode()
        self.send_response(ma)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Content-Length", str(len(b)))
        self.end_headers()
        self.wfile.write(b)

    def loi(self, ma, msg):
        self.tra(ma, {"success": False, "message": msg})

    def ok(self, data):
        self.tra(200, {"success": True, "data": data})

    def than(self):
        try:
            return json.loads(self.rfile.read(int(self.headers.get("Content-Length") or 0)) or b"{}")
        except ValueError:
            return None

    def loi_gia(self, duong):
        """Lỗi cài sẵn bằng /_thu/loi: True nếu đã trả lỗi."""
        c = LOI.get(duong)
        if not c or c[0] <= 0:
            return False
        c[0] -= 1
        self.loi(c[1], f"Lỗi giả {c[1]} (QLĐT giả)")
        return True

    def do_POST(self):
        u = urlparse(self.path)
        p = u.path.rstrip("/").split("/")
        if u.path == "/api/v1/auth/login":
            body = self.than()
            if body is None:
                return self.loi(400, "JSON hỏng")
            n = NGUOI.get(body.get("tai_khoan"))
            if n is None or body.get("mat_khau") != MAT_KHAU:
                return self.loi(401, "Sai tài khoản hoặc mật khẩu")
            return self.tra(200, {"success": True, "data": {"token": "jwt-gia", "user": {**n, "tai_khoan": body["tai_khoan"]}}})
        if self.headers.get("X-Tich-Hop-Key") != KHOA:
            return self.loi(401, "Sai khoá tích hợp")
        body = self.than()
        if body is None:
            return self.loi(400, "JSON hỏng")
        with KHOA_DL:
            if p[1:5] == ["api", "v1", "tich-hop", "hoc-code"] and len(p) == 8 and p[5] == "buoi" and p[7] == "diem-danh-online":
                if self.loi_gia("diem-danh-online"):
                    return
                b = BUOI.get(p[6].lower())
                if b is None:
                    TONG_GHI["?"] = TONG_GHI.get("?", 0) + 1
                    return self.loi(404, "Không tìm thấy buổi học")
                TONG_GHI[b["lop_id"]] = TONG_GHI.get(b["lop_id"], 0) + 1
                ma, kq = ghi_diem_danh_online(b, body)
                return self.ok(kq) if ma == 200 else self.loi(ma, kq)
            if p[1:5] == ["api", "v1", "tich-hop", "hoc-code"] and len(p) == 8 and p[5] == "buoi" and p[7] == "gv-vao-lop":
                bid = p[6].lower()
                SO_LAN_GOI_GV[bid] = SO_LAN_GOI_GV.get(bid, 0) + 1
                if self.loi_gia("gv-vao-lop"):
                    return
                b = BUOI.get(bid)
                if b is None:
                    return self.loi(404, "Không tìm thấy buổi học")
                ma, kq = ghi_gv_vao_lop(b, body)
                return self.ok(kq) if ma == 200 else self.loi(ma, kq)
            if p[1:4] == ["api", "v1", "_thu"] and len(p) == 5:
                return self.thu_post(p[4], body)
        self.loi(404, "Không có đường dẫn này")

    def thu_post(self, ten, body):
        if ten == "dat-lai":
            dat_lai()
            return self.ok({})
        if ten == "buoi":
            lop_id = str(body.get("lop_id", "")).lower()
            if lop_id not in CAC_LOP:
                return self.loi(404, "Không có lớp này")
            now = bay_gio()
            for bid in [k for k, b in BUOI.items() if b["lop_id"] == lop_id]:
                del BUOI[bid]
            moi = []
            for x in body.get("buoi") or []:
                bid = str(x.get("id") or uuid.uuid4()).lower()
                b = tao_buoi(bid, lop_id, now + timedelta(seconds=float(x.get("bat_dau_sau_giay", 0))),
                             int(x.get("thoi_luong") or 60), x.get("trang_thai") or "theo_ke_hoach", x.get("giao_vien_thay"))
                BUOI[bid] = b
                moi.append(b)
            for k in [k for k in DIEM_DANH if k[0] not in BUOI]:
                del DIEM_DANH[k]
            for k in [k for k in GV_VAO if k[0] not in BUOI]:
                del GV_VAO[k]
            return self.ok({"buoi": [buoi_json(b) for b in sorted(moi, key=lambda b: b["ngay_gio"])]})
        if ten == "diem-danh":
            bid, hv = str(body.get("buoi_id", "")).lower(), str(body.get("hoc_vien_id", "")).lower()
            if bid not in BUOI:
                return self.loi(404, "Không tìm thấy buổi học")
            tt = body.get("trang_thai")
            if tt not in ("co_mat", "tre", "vang", "co_phep"):
                return self.loi(400, "Trạng thái không hợp lệ")
            g = doc_gio(body.get("gio_vao")) if body.get("gio_vao") else None
            DIEM_DANH[(bid, hv)] = {"trang_thai": tt, "gio_vao": g, "ghi_chu": body.get("ghi_chu") or "", "updated_at": bay_gio()}
            return self.ok(dong_json(hv, DIEM_DANH[(bid, hv)]))
        if ten == "don-bao-nghi":
            bid, hv = str(body.get("buoi_id", "")).lower(), str(body.get("hoc_vien_id", "")).lower()
            DON[(bid, hv)] = body.get("trang_thai") or "da_duyet"
            return self.ok({})
        if ten == "loi":
            duong = body.get("duong")
            if duong not in ("diem-danh-online", "buoi", "gv-vao-lop"):
                return self.loi(400, "duong phải là diem-danh-online, buoi hoặc gv-vao-lop")
            so_lan = body.get("so_lan")
            LOI[duong] = [1 if so_lan is None else int(so_lan), int(body.get("ma") or 503)]   # so_lan 0 = bỏ lỗi đã cài
            return self.ok({})
        self.loi(404, "Không có đường dẫn này")

    def do_GET(self):
        u = urlparse(self.path)
        q = parse_qs(u.query)
        p = u.path.rstrip("/").split("/")
        if self.headers.get("X-Tich-Hop-Key") != KHOA:
            return self.loi(401, "Sai khoá tích hợp")
        with KHOA_DL:
            if p[1:4] == ["api", "v1", "_thu"] and len(p) == 5 and p[4] == "diem-danh":
                bid = (q.get("buoi_id") or [""])[0].lower()
                if bid not in BUOI:
                    return self.loi(404, "Không tìm thấy buổi học")
                return self.ok({"diem_danh": diem_danh_cua(bid), "bao_vang": BAO_VANG.get(bid, {}),
                                "so_lan_ghi_online": SO_LAN_GHI.get(bid, 0), "trang_thai_buoi": BUOI[bid]["trang_thai"]})
            if p[1:4] == ["api", "v1", "_thu"] and len(p) == 5 and p[4] == "gv-vao-lop":
                bid = (q.get("buoi_id") or [""])[0].lower()
                if bid not in BUOI:
                    return self.loi(404, "Không tìm thấy buổi học")
                ds = [{k: v for k, v in gv_vao_json(bid, uid, None, None).items() if k not in ("ket_qua", "ly_do")}
                      for (b, uid) in GV_VAO if b == bid]
                return self.ok({"gv_vao": ds, "so_lan_goi": SO_LAN_GOI_GV.get(bid, 0), "so_lan_doi": SO_LAN_DOI_GV.get(bid, 0)})
            if p[1:4] == ["api", "v1", "_thu"] and len(p) == 5 and p[4] == "tong-ghi":
                return self.ok({"theo_lop": dict(TONG_GHI), "tong": sum(TONG_GHI.values())})
            if p[1:5] != ["api", "v1", "tich-hop", "hoc-code"]:
                return self.loi(404, "Không có đường dẫn này")
            if len(p) == 7 and p[5] == "hoc-sinh":
                tk = next((k for k, v in HS_USER.items() if v == p[6]), None)
                if tk is None:
                    return self.loi(404, "Tài khoản này chưa gắn với học viên nào")
                lop = [l for l in (LOP_ONLINE, LOP_OFFLINE) if tk in GHI_DANH[l["id"]]]
                return self.ok({"hoc_vien": HOC_VIEN[tk], "lop": lop, "muc_hoc_code": None})
            if len(p) == 8 and p[5] == "nguoi-day" and p[7] == "lop":
                uid = p[6]
                if uid in (GV1, ADMIN1):
                    return self.ok([{**l, "hoc_vien": hoc_vien_cua_lop(l), "day_thay": False, "day_thay_buoi": []} for l in (LOP_ONLINE, LOP_OFFLINE)])
                if uid == GV2:
                    ids = lop_day_thay(GV2, bay_gio())
                    return self.ok([{**CAC_LOP[i], "hoc_vien": hoc_vien_cua_lop(CAC_LOP[i]), "day_thay": True, "day_thay_buoi": b}
                                    for i, b in ids.items()])
                if uid in HS_USER.values() or uid == PH1:
                    return self.ok([])
                return self.loi(404, "Không có người dùng này")
            if len(p) == 8 and p[5] == "lop" and p[7] == "buoi":
                if self.loi_gia("buoi"):
                    return
                lop_id = p[6].lower()
                if lop_id not in CAC_LOP:
                    return self.loi(404, "Không có lớp này")
                now = bay_gio()
                moc = {}
                for ten, mac_dinh in (("tu", now - timedelta(days=1)), ("den", now + timedelta(days=14))):
                    gt = (q.get(ten) or [""])[0]
                    moc[ten] = doc_gio(gt) if gt else mac_dinh
                    if moc[ten] is None:
                        return self.loi(400, f"{ten} phải là mốc giờ ISO 8601 có độ lệch múi giờ")
                tu, den = moc["tu"], moc["den"]
                if den < tu or den - tu > timedelta(days=62):
                    return self.loi(400, "Khoảng thời gian không hợp lệ (tối đa 62 ngày)")
                ds = sorted((b for b in BUOI.values() if b["lop_id"] == lop_id and tu <= b["ngay_gio"] <= den),
                            key=lambda b: (b["ngay_gio"], b["id"]))
                return self.ok({"lop_id": lop_id, "bay_gio": iso(now), "buoi": [buoi_json(b) for b in ds]})
            if len(p) == 8 and p[5] == "buoi" and p[7] == "diem-danh":
                b = BUOI.get(p[6].lower())
                if b is None:
                    return self.loi(404, "Không tìm thấy buổi học")
                return self.ok({"buoi": buoi_json(b, co_lop_id=True), "hoc_vien": hoc_vien_dang_hoc(b["lop_id"]),
                                "diem_danh": diem_danh_cua(b["id"]),
                                "don_bao_nghi": [{"hoc_vien_id": hv, "trang_thai": tt} for (bid, hv), tt in DON.items() if bid == b["id"]]})
        self.loi(404, "Không có đường dẫn này")

    def log_message(self, fmt, *args):
        sys.stderr.write("qldt-gia: " + fmt % args + "\n")


if __name__ == "__main__":
    ap = argparse.ArgumentParser(description="QLĐT giả cho hoc-online")
    ap.add_argument("cong", nargs="?", type=int, default=18080)
    ap.add_argument("--buoi-sau-giay", type=float, default=600, help="buổi mặc định bắt đầu sau chừng này giây")
    ap.add_argument("--thoi-luong", type=int, default=240, help="thời lượng buổi mặc định (phút)")
    a = ap.parse_args()
    CAU_HINH.update(buoi_sau_giay=a.buoi_sau_giay, thoi_luong=a.thoi_luong)
    dat_lai()
    print(f"QLĐT giả chạy ở http://localhost:{a.cong}/api/v1 (khoá tích hợp: {KHOA})", flush=True)
    MayChu(("127.0.0.1", a.cong), XuLy).serve_forever()
