"""Luật chơi "Robo phiêu lưu": code Python của học sinh điều khiển Robo trên bản đồ ô vuông.

Một file chạy ở hai nơi, cho cùng một kết quả:
- Trình duyệt: phieu-luu-worker.js nạp file này vào Pyodide (import luat_choi) rồi gọi chay_json / cham_json.
- Máy chủ, test: `python3 -I luat_choi.py` đọc {"viec": "chay" | "cham", "code", "man", "chiSo"} từ stdin,
  in kết quả JSON ra stdout.

Chỉ dùng thư viện chuẩn. Code học sinh chạy chung tiến trình với luật chơi nên không chống được gian lận:
kết quả chấm ở trình duyệt chỉ để luyện tập. Muốn tính điểm thật thì chạy lại file này trong hộp cách ly.

Bản đồ là danh sách dòng dài bằng nhau, mỗi ký tự một ô:
    #  tường      .  nền      R  chỗ Robo đứng lúc đầu
    C  cờ (đích)  *  đá quý   ^  bẫy
    B  bảng số: Robo đứng lên rồi robo.doc_bang() đọc giá trị, ghi ở "bang": {"hàng,cột": giá trị} của bản đồ
    D  cửa khoá: robo.mo_cua(mã) khi đứng cạnh cửa; mã đúng ghi ở "maCua" của bản đồ (một giá trị, hoặc
       {"hàng,cột": giá trị} nếu mỗi cửa một mã). Sai mã là thua: không đoán mò được.

Thắng khi code chạy xong mà Robo đạt mục tiêu (đứng trên cờ, nhặt hết đá quý). Chạm cờ giữa chừng chưa tính:
nếu tính thì `robo.di_phai(20)` qua được mọi đường hầm ngắn hơn, bản đồ ẩn không còn tác dụng.
"""

import ast
import io
import json
import sys

TEN_FILE = "bai.py"         # tên file của code học sinh (để tìm số dòng trong traceback)
TOI_DA_BUOC = 300           # đi / nhặt / nhảy quá chừng này bước thì dừng: vòng lặp không dừng mà vẫn đi
TOI_DA_DONG_CHAY = 50_000   # số dòng code học sinh được chạy: vòng lặp không dừng mà không đi
TOI_DA_NHIN = 5_000         # số lần dùng cảm biến (co_tuong, thay_da_quy...)
TOI_DA_IN = 200             # số dòng print giữ lại

HUONG = {"len": (-1, 0), "xuong": (1, 0), "trai": (0, -1), "phai": (0, 1)}
VIET_DAU = {"lên": "len", "xuống": "xuong", "trái": "trai", "phải": "phai"}
CHU_HUONG = {"len": "lên", "xuong": "xuống", "trai": "sang trái", "phai": "sang phải"}

LENH = ("di_len", "di_xuong", "di_trai", "di_phai", "nhat", "nhay",
        "co_tuong", "co_bay", "thay_da_quy", "den_dich", "doc_bang", "mo_cua",
        # kiểu chơi thêm: vẽ tranh, kho hộp, quái tuần tra, nông trại
        "to_mau", "mau_o", "nhac_hop", "dat_hop", "xem_hop", "so_hop", "dang_cam",
        "doi", "co_quai", "gieo", "tuoi", "thu_hoach", "xem_dat")
LENH_CO_BAN = LENH[:12]
# Màu của cọ vẽ (viết có dấu cũng được: "đỏ", "vàng"...).
MAU = ("do", "cam", "vang", "xanh", "lam", "tim", "hong", "nau", "den", "trang")
_BO_DAU = str.maketrans("đỏàáảãạăằắẳẵặâầấẩẫậèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵ",
                        "doaaaaaaaaaaaaaaaaaeeeeeeeeeeeiiiiiooooooooooooooooouuuuuuuuuuuyyyyy")
# Lệnh cần trang bị (lệnh không có trong bảng: Robo có sẵn). Trang phieu-luu.js ghi lại cùng tên này.
TRANG_BI = {"co_tuong": "Kính dò đường", "co_bay": "Kính dò đường", "thay_da_quy": "Kính dò đường",
            "den_dich": "Kính dò đường", "nhay": "Giày lò xo", "doc_bang": "Bộ giải mã", "mo_cua": "Bộ giải mã",
            "to_mau": "Cọ vẽ", "mau_o": "Cọ vẽ", "nhac_hop": "Tay nâng", "dat_hop": "Tay nâng", "xem_hop": "Tay nâng",
            "so_hop": "Tay nâng", "dang_cam": "Tay nâng", "doi": "Đồng hồ cát", "co_quai": "Kính dò đường",
            "gieo": "Bộ làm vườn", "tuoi": "Bộ làm vườn", "thu_hoach": "Bộ làm vườn", "xem_dat": "Bộ làm vườn"}
SACH = {"for": "Sách Vòng Lặp For", "while": "Sách Vòng Lặp While", "if": "Sách Điều Kiện If",
        "def": "Sách Phép Thuật Def"}
NUT_CU_PHAP = ((ast.For, "for"), (ast.AsyncFor, "for"), (ast.ListComp, "for"), (ast.SetComp, "for"),
               (ast.DictComp, "for"), (ast.GeneratorExp, "for"), (ast.While, "while"), (ast.If, "if"),
               (ast.IfExp, "if"), (ast.BoolOp, "if"), (ast.FunctionDef, "def"), (ast.AsyncFunctionDef, "def"),
               (ast.Lambda, "def")) + (((ast.Match, "if"),) if hasattr(ast, "Match") else ())
# and/or cũng tính là "if": chương chưa học if thì `x and robo.di_phai()` không thay được câu lệnh if.


class _Dung(BaseException):
    """Dừng code học sinh (thắng hoặc thua). BaseException: `except Exception:` của học sinh không bắt mất."""


class LoiLenh(ValueError):
    """Gọi lệnh của Robo sai cách (hướng lạ, số ô âm...): báo nguyên văn cho học sinh."""


class KhongCoLenh(AttributeError):
    """robo.<tên không có>."""


def _o(khoa):
    """"hàng,cột" → (hàng, cột)."""
    r, c = str(khoa).split(",")
    return int(r), int(c)


def _dong_hoc_sinh():
    """Dòng code học sinh đang chạy (khung gần nhất thuộc bai.py), None nếu không có."""
    f = sys._getframe(1)
    while f is not None and f.f_code.co_filename != TEN_FILE:
        f = f.f_back
    return f.f_lineno if f is not None else None


class TheGioi:
    """Trạng thái một bản đồ trong lúc chạy và danh sách sự kiện để trang vẽ lại."""

    def __init__(self, ban_do, man):
        o = ban_do.get("o") or []
        if not o or any(len(h) != len(o[0]) for h in o):
            raise ValueError("Bản đồ phải là các dòng dài bằng nhau.")
        cac_o = [(r, c, x) for r, h in enumerate(o) for c, x in enumerate(h)]
        la = {x for _, _, x in cac_o} - set("#.RC*^BDG")
        robo = [(r, c) for r, c, x in cac_o if x == "R"]
        co = [(r, c) for r, c, x in cac_o if x == "C"]
        if la or len(robo) != 1 or len(co) > 1:
            raise ValueError("Bản đồ cần đúng một R, nhiều nhất một C, chỉ dùng các ký tự # . R C * ^ B D G")
        self.o = o
        self.vi_tri = robo[0]
        self.co = co[0] if co else None
        self.da_quy = {(r, c) for r, c, x in cac_o if x == "*"}
        self.bay = {(r, c) for r, c, x in cac_o if x == "^"}
        self.bang = {_o(k): v for k, v in (ban_do.get("bang") or {}).items()}
        if {(r, c) for r, c, x in cac_o if x == "B"} != set(self.bang) or any(v is None for v in self.bang.values()):
            raise ValueError("Mỗi ô B cần đúng một giá trị trong \"bang\" (khoá \"hàng,cột\").")
        self.cua = {(r, c) for r, c, x in cac_o if x == "D"}
        ma = ban_do.get("maCua")
        self.ma_cua = {_o(k): v for k, v in ma.items()} if isinstance(ma, dict) else {d: ma for d in self.cua}
        if self.cua and (set(self.ma_cua) != self.cua or any(v is None for v in self.ma_cua.values())):
            raise ValueError("Bản đồ có cửa D thì cần \"maCua\" cho mọi cửa.")
        self.tong_da = len(self.da_quy)
        muc = man.get("mucTieu") or {"denDich": True}
        self.can_den_dich = bool(muc.get("denDich"))
        self.can_nhat_het = bool(muc.get("nhatHet"))
        if self.can_den_dich and self.co is None:
            raise ValueError("Màn yêu cầu tới cờ nhưng bản đồ không có C.")

        def tren_nen(k, ten):
            r, c = _o(k)
            if not (0 <= r < len(o) and 0 <= c < len(o[0])) or o[r][c] in "#D":
                raise ValueError(f"{ten} ở ô {k} phải nằm trên nền (không phải tường, cửa).")
            return r, c

        # Vẽ tranh: "tranh" = {"hàng,cột": màu} hình phải vẽ; ô đã tô của Robo ở self.mau.
        self.tranh = {tren_nen(k, "Ô tranh"): self._chuan_mau(v) for k, v in (ban_do.get("tranh") or {}).items()}
        self.mau = {}
        self.can_ve_tranh = bool(muc.get("veTranh"))
        if self.can_ve_tranh and not self.tranh:
            raise ValueError("Màn vẽ tranh cần \"tranh\" trong mọi bản đồ.")
        # Kho hộp: "hop" = {"hàng,cột": [số dưới cùng, ..., số trên cùng]}, "dichHop" = các chồng phải xếp được.
        self.hop = {tren_nen(k, "Chồng hộp"): list(v) for k, v in (ban_do.get("hop") or {}).items()}
        if any(not isinstance(x, int) or isinstance(x, bool) or x < 1 for v in self.hop.values() for x in v):
            raise ValueError("Hộp mang số nguyên dương.")
        self.dich_hop = {tren_nen(k, "Chồng hộp đích"): list(v) for k, v in (ban_do.get("dichHop") or {}).items()}
        self.ha_noi = bool(ban_do.get("haNoi"))   # luật tháp Hà Nội: không đặt hộp số to lên hộp số nhỏ hơn
        self.cam = None
        self.can_xep_hop = bool(muc.get("xepHop"))
        if self.can_xep_hop and not self.dich_hop:
            raise ValueError("Màn xếp hộp cần \"dichHop\" trong mọi bản đồ.")
        # Quái tuần tra: [{"o": [hàng, cột], "huong": "phai"}]: mỗi bước của Robo, quái đi 1 ô, gặp tường thì quay lại.
        self.quai = []
        for q in ban_do.get("quai") or []:
            r, c = tren_nen(f"{q['o'][0]},{q['o'][1]}", "Quái")
            dr, dc = HUONG[self._chuan_huong(q.get("huong", "phai"))]
            self.quai.append({"o": (r, c), "dr": dr, "dc": dc})
        if any(q["o"] == self.vi_tri for q in self.quai):
            raise ValueError("Quái không được đứng trùng chỗ Robo lúc đầu.")
        # Nông trại: ô G là đất trồng; "dat" = {"hàng,cột": số lần còn phải tưới} cho cây có sẵn (0 = đã chín).
        self.dat = {(r, c): -1 for r, c, x in cac_o if x == "G"}
        for k, v in (ban_do.get("dat") or {}).items():
            if _o(k) not in self.dat or not isinstance(v, int) or v < -1:
                raise ValueError(f"\"dat\" ô {k}: phải là ô G và số ≥ -1.")
            self.dat[_o(k)] = v
        self.so_lan_tuoi = int(ban_do.get("soLanTuoi", 2))
        self.da_thu = 0
        self.can_thu = int(ban_do.get("canThu", 0))
        self.can_thu_hoach = bool(muc.get("thuHoach"))
        if self.can_thu_hoach and self.can_thu < 1:
            raise ValueError("Màn nông trại cần \"canThu\" (số cây phải thu hoạch) trong mọi bản đồ.")
        self.lenh = set(man["lenh"]) if "lenh" in man else set(LENH)
        self.so_buoc = 0
        self.so_lan_nhin = 0
        self.su_kien = []
        self.ket_thuc = None
        self.dong_ngoai = None   # dòng code tiến trình con báo kèm lệnh (chạy tách tiến trình)

    # ------------------------------------------------------------------ tiện ích

    def _dong(self):
        return self.dong_ngoai if self.dong_ngoai is not None else _dong_hoc_sinh()

    def _ghi(self, loai, **them):
        self.su_kien.append({"loai": loai, "buoc": self.so_buoc, "dong": self._dong(), **them})

    def _dung(self, loai, thong_bao, o=None):
        if self.ket_thuc is None:
            self.ket_thuc = {"loai": loai, "thongBao": thong_bao, "dong": self._dong(),
                             "o": list(o) if o else None}
        raise _Dung()

    def _kiem_lenh(self, ten):
        if self.ket_thuc is not None:
            raise _Dung()  # học sinh bắt mất lần dừng trước bằng try/except: dừng tiếp, kết quả giữ như cũ
        if ten not in self.lenh:
            self._dung("khoa-lenh", f"Robo chưa có {TRANG_BI[ten]} nên chưa dùng được robo.{ten}() ở màn này."
                       if ten in TRANG_BI else f"Màn này chưa dùng được robo.{ten}().")

    def _them_buoc(self, n):
        if self.so_buoc + n > TOI_DA_BUOC:
            self._dung("qua-so-buoc", f"Robo mệt quá: đã làm {self.so_buoc} bước mà chưa xong. "
                                      "Em xem vòng lặp có dừng được không nhé.")
        self.so_buoc += n

    def _la_tuong(self, r, c):
        """Ô không đi vào được: ngoài bản đồ, tường, hoặc cửa còn khoá."""
        return not (0 <= r < len(self.o) and 0 <= c < len(self.o[0])) or self.o[r][c] == "#" or (r, c) in self.cua

    @staticmethod
    def _chuan_huong(huong):
        h = str(huong).strip().lower()
        h = VIET_DAU.get(h, h)
        if h not in HUONG:
            raise LoiLenh(f"Robo không hiểu hướng {huong!r}. Hướng chỉ có \"len\", \"xuong\", \"trai\", \"phai\".")
        return h

    def _ben_canh(self, huong):
        dr, dc = HUONG[self._chuan_huong(huong)]
        return self.vi_tri[0] + dr, self.vi_tri[1] + dc

    def _dat_muc_tieu(self):
        return ((not self.can_den_dich or self.vi_tri == self.co)
                and (not self.can_nhat_het or not self.da_quy)
                and (not self.can_ve_tranh or self.mau == self.tranh)
                and (not self.can_xep_hop or (self._hop_dung() and self.cam is None))
                and (not self.can_thu_hoach or self.da_thu >= self.can_thu))

    def _hop_dung(self):
        return all(self.hop.get(k, []) == v for k, v in self.dich_hop.items())

    def _loi_thang(self):
        xong = []
        if self.can_ve_tranh:
            xong.append(f"vẽ xong bức tranh {len(self.tranh)} ô")
        if self.can_xep_hop:
            xong.append("xếp đúng mọi chồng hộp")
        if self.can_thu_hoach:
            xong.append(f"thu hoạch {self.da_thu} cây")
        if self.can_nhat_het and self.tong_da:
            xong.append(f"nhặt đủ {self.tong_da} viên đá quý")
        if self.can_den_dich:
            xong.append("tới cờ")
        return "Robo đã " + ", ".join(xong) + "!" if xong else "Robo đã xong nhiệm vụ!"

    @staticmethod
    def _chuan_mau(mau):
        m = str(mau).strip().lower().translate(_BO_DAU).replace(" ", "")
        m = {"xanhla": "xanh", "xanhlam": "lam", "xanhduong": "lam", "red": "do", "yellow": "vang", "green": "xanh",
             "blue": "lam", "black": "den", "white": "trang", "orange": "cam", "purple": "tim", "pink": "hong",
             "brown": "nau"}.get(m, m)
        if m not in MAU:
            raise LoiLenh(f"Cọ vẽ không có màu {mau!r}. Màu có: " + ", ".join(f'"{x}"' for x in MAU) + ".")
        return m

    def _bi_bat(self, o):
        self._ghi("bi-bat", o=list(o))
        self._dung("bi-bat", "Robo bị quái bắt! Em canh lúc quái đi xa rồi hãy qua (robo.doi() để đứng chờ).", o=o)

    def _sau_buoc(self, tu, so=1, gan=True):
        """Sau mỗi bước của Robo (tu = chỗ Robo vừa rời đi), mỗi con quái đi 1 ô theo hướng của nó, gặp tường/cửa thì
        quay đầu. Robo đi vào ô có quái, quái đi vào ô Robo, hay hai bên đi xuyên qua nhau: Robo bị bắt."""
        if not self.quai:
            return
        for _ in range(so):
            if any(q["o"] == self.vi_tri for q in self.quai):
                self._bi_bat(self.vi_tri)
            bat = None
            for q in self.quai:
                cu = q["o"]
                moi = (cu[0] + q["dr"], cu[1] + q["dc"])
                if self._la_tuong(*moi):
                    q["dr"], q["dc"] = -q["dr"], -q["dc"]
                    moi = (cu[0] + q["dr"], cu[1] + q["dc"])
                    if self._la_tuong(*moi):
                        moi = cu
                q["o"] = moi
                if moi == self.vi_tri or (moi == tu and cu == self.vi_tri):
                    bat = self.vi_tri
            if self.su_kien and gan:
                self.su_kien[-1]["quai"] = [list(q["o"]) for q in self.quai]
            if bat:
                self._bi_bat(bat)
            tu = self.vi_tri

    def _toi_o_moi(self, loai, tu, huong):
        self._ghi(loai, tu=list(tu), den=list(self.vi_tri), huong=huong)
        if self.vi_tri in self.bay:
            self._ghi("roi-bay", o=list(self.vi_tri))
            self._dung("roi-bay", "Robo rơi xuống bẫy!", o=self.vi_tri)

    # ------------------------------------------------------------------ hành động (tốn bước)

    def di(self, huong, so_o=1):
        self._kiem_lenh("di_" + huong)
        if isinstance(so_o, bool) or not isinstance(so_o, int) or so_o < 1:
            raise LoiLenh(f"Số ô phải là số nguyên dương, ví dụ robo.di_{huong}(3).")
        dr, dc = HUONG[huong]
        for _ in range(so_o):
            self._kiem_lenh("di_" + huong)
            self._them_buoc(1)
            tu = self.vi_tri
            moi = (tu[0] + dr, tu[1] + dc)
            if self._la_tuong(*moi):
                self._ghi("dam-tuong", tu=list(tu), o=list(moi), huong=huong)
                self._dung("dam-tuong", f"Robo đâm vào cửa đang khoá khi đi {CHU_HUONG[huong]}: mở cửa bằng robo.mo_cua(mã) trước."
                           if moi in self.cua else f"Robo đâm vào tường khi đi {CHU_HUONG[huong]}.", o=moi)
            self.vi_tri = moi
            self._toi_o_moi("di", tu, huong)
            self._sau_buoc(tu)

    def nhay(self, huong):
        self._kiem_lenh("nhay")
        h = self._chuan_huong(huong)
        self._them_buoc(2)
        dr, dc = HUONG[h]
        tu = self.vi_tri
        giua, moi = (tu[0] + dr, tu[1] + dc), (tu[0] + 2 * dr, tu[1] + 2 * dc)
        for o, ly_do in ((giua, "tường cao quá, không nhảy qua được"), (moi, "chỗ đáp xuống là tường")):
            if self._la_tuong(*o):
                self._ghi("dam-tuong", tu=list(tu), o=list(o), huong=h, nhay=True)
                self._dung("dam-tuong", f"Robo nhảy {CHU_HUONG[h]} nhưng {ly_do}.", o=o)
        if self.quai:   # bước 1 của cú nhảy: Robo ở trên ô giữa, quái đi qua đó là bắt được
            self.vi_tri = giua
            try:
                self._sau_buoc(tu, 1, gan=False)
            except _Dung:
                self._ghi("nhay", tu=list(tu), den=list(giua), huong=h, quai=[list(q["o"]) for q in self.quai])
                raise
        self.vi_tri = moi
        self._toi_o_moi("nhay", tu, h)
        if self.quai:
            self._sau_buoc(giua, 1)

    def nhat(self):
        self._kiem_lenh("nhat")
        self._them_buoc(1)
        if self.vi_tri in self.da_quy:
            self.da_quy.discard(self.vi_tri)
            self._ghi("nhat", o=list(self.vi_tri), con=len(self.da_quy))
        else:
            self._ghi("nhat-hut", o=list(self.vi_tri))
        self._sau_buoc(self.vi_tri)

    def mo_cua(self, ma):
        self._kiem_lenh("mo_cua")
        r, c = self.vi_tri
        canh = [d for d in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)) if d in self.cua]
        if not canh:
            raise LoiLenh("Cạnh Robo không có cửa nào đang khoá. Em đưa Robo tới sát cửa rồi mới mở.")
        self._them_buoc(1)
        dung = [d for d in canh if ma == self.ma_cua[d] and isinstance(ma, str) == isinstance(self.ma_cua[d], str)]
        if not dung:
            self._ghi("sai-ma", o=list(canh[0]), ma=ma if isinstance(ma, (int, float, str)) else repr(ma))
            self._dung("sai-ma", f"Mã {ma!r} không đúng nên cửa vẫn khoá.", o=canh[0])
        for d in dung:
            self.cua.discard(d)
            self._ghi("mo-cua", o=list(d), ma=ma)
        self._sau_buoc(self.vi_tri)

    def doi(self):
        self._kiem_lenh("doi")
        self._them_buoc(1)
        self._ghi("doi", o=list(self.vi_tri))
        self._sau_buoc(self.vi_tri)

    def to_mau(self, mau):
        self._kiem_lenh("to_mau")
        m = self._chuan_mau(mau)
        self._them_buoc(1)
        self.mau[self.vi_tri] = m
        self._ghi("to", o=list(self.vi_tri), mau=m)
        self._sau_buoc(self.vi_tri)

    def nhac_hop(self):
        self._kiem_lenh("nhac_hop")
        if self.cam is not None:
            raise LoiLenh("Tay nâng của Robo đang cầm một hộp rồi: đặt xuống (robo.dat_hop()) rồi mới nhấc hộp khác.")
        chong = self.hop.get(self.vi_tri)
        if not chong:
            raise LoiLenh("Ô Robo đang đứng không có hộp nào để nhấc.")
        self._them_buoc(1)
        self.cam = chong.pop()
        self._ghi("nhac-hop", o=list(self.vi_tri), so=self.cam)
        self._sau_buoc(self.vi_tri)

    def dat_hop(self):
        self._kiem_lenh("dat_hop")
        if self.cam is None:
            raise LoiLenh("Robo đang không cầm hộp nào để đặt.")
        chong = self.hop.setdefault(self.vi_tri, [])
        self._them_buoc(1)
        if self.ha_noi and chong and chong[-1] < self.cam:
            self._ghi("sai-hop", o=list(self.vi_tri), so=self.cam)
            self._dung("sai-hop", f"Hộp số {self.cam} to hơn hộp số {chong[-1]} bên dưới: luật tháp không cho đặt hộp to lên hộp nhỏ.",
                       o=self.vi_tri)
        chong.append(self.cam)
        self._ghi("dat-hop", o=list(self.vi_tri), so=self.cam)
        self.cam = None
        self._sau_buoc(self.vi_tri)

    def _o_dat(self, ten):
        if self.vi_tri not in self.dat:
            raise LoiLenh(f"Ô Robo đang đứng không phải đất trồng: robo.{ten}() chỉ làm được trên ô đất.")

    def gieo(self):
        self._kiem_lenh("gieo")
        self._o_dat("gieo")
        if self.dat[self.vi_tri] != -1:
            raise LoiLenh("Ô đất này đã có cây rồi.")
        self._them_buoc(1)
        self.dat[self.vi_tri] = self.so_lan_tuoi
        self._ghi("gieo", o=list(self.vi_tri), con=self.so_lan_tuoi)
        self._sau_buoc(self.vi_tri)

    def tuoi(self):
        self._kiem_lenh("tuoi")
        self._o_dat("tuoi")
        self._them_buoc(1)
        if self.dat[self.vi_tri] > 0:
            self.dat[self.vi_tri] -= 1
            self._ghi("tuoi", o=list(self.vi_tri), con=self.dat[self.vi_tri])
        else:
            self._ghi("tuoi-hut", o=list(self.vi_tri))   # đất trống hay cây đã chín: tưới thừa, phí 1 bước
        self._sau_buoc(self.vi_tri)

    def thu_hoach(self):
        self._kiem_lenh("thu_hoach")
        self._o_dat("thu_hoach")
        k = self.dat[self.vi_tri]
        if k == -1:
            raise LoiLenh("Ô đất này chưa có cây để thu hoạch.")
        self._them_buoc(1)
        if k > 0:
            self._ghi("hai-non", o=list(self.vi_tri))
            self._dung("hai-non", f"Cây chưa chín: còn phải tưới {k} lần nữa. Hái non là hỏng cây!", o=self.vi_tri)
        self.dat[self.vi_tri] = -1
        self.da_thu += 1
        self._ghi("thu", o=list(self.vi_tri), da=self.da_thu)
        self._sau_buoc(self.vi_tri)

    # ------------------------------------------------------------------ cảm biến (không tốn bước)

    def doc_bang(self):
        self._nhin("doc_bang")
        if self.vi_tri not in self.bang:
            raise LoiLenh("Ô Robo đang đứng không có bảng số. Em đưa Robo đứng lên ô có bảng rồi đọc nhé.")
        v = self.bang[self.vi_tri]
        return json.loads(json.dumps(v)) if isinstance(v, (list, dict)) else v   # bản sao: code sửa mảng đọc được không sửa bản đồ


    def _nhin(self, ten):
        self._kiem_lenh(ten)
        self.so_lan_nhin += 1
        if self.so_lan_nhin > TOI_DA_NHIN:
            so = f"{TOI_DA_NHIN:,}".replace(",", ".")
            self._dung("qua-lau", f"Robo đã nhìn quanh {so} lần mà vẫn chưa xong: có thể vòng lặp không bao giờ dừng.")

    def co_tuong(self, huong):
        self._nhin("co_tuong")
        return self._la_tuong(*self._ben_canh(huong))

    def co_bay(self, huong):
        self._nhin("co_bay")
        return self._ben_canh(huong) in self.bay

    def thay_da_quy(self):
        self._nhin("thay_da_quy")
        return self.vi_tri in self.da_quy

    def den_dich(self):
        self._nhin("den_dich")
        return self.vi_tri == self.co

    def mau_o(self):
        self._nhin("mau_o")
        return self.mau.get(self.vi_tri, "")

    def xem_hop(self):
        self._nhin("xem_hop")
        chong = self.hop.get(self.vi_tri)
        return chong[-1] if chong else 0

    def so_hop(self):
        self._nhin("so_hop")
        return len(self.hop.get(self.vi_tri) or [])

    def dang_cam(self):
        self._nhin("dang_cam")
        return self.cam or 0

    def co_quai(self, huong):
        self._nhin("co_quai")
        o = self._ben_canh(huong)
        return any(q["o"] == o for q in self.quai)

    def xem_dat(self):
        self._nhin("xem_dat")
        return self.dat.get(self.vi_tri, -2)

    def ket_luan_cuoi(self):
        """Code chạy hết mà chưa thắng/thua: đạt mục tiêu thì thắng, không thì báo còn thiếu gì."""
        if self._dat_muc_tieu():
            self._ghi("thang", o=list(self.vi_tri))
            return {"loai": "thang", "thongBao": self._loi_thang(), "dong": None, "o": list(self.vi_tri)}
        thieu = []
        if self.can_den_dich and self.vi_tri != self.co:
            thieu.append("Robo chưa tới cờ")
        if self.can_nhat_het and self.da_quy:
            thieu.append(f"còn {len(self.da_quy)} viên đá quý chưa nhặt")
        if self.can_ve_tranh and self.mau != self.tranh:
            sai = sum(1 for k in set(self.tranh) | set(self.mau) if self.tranh.get(k) != self.mau.get(k))
            thieu.append(f"bức tranh còn {sai} ô chưa đúng (thiếu, sai màu hoặc tô thừa)")
        if self.can_xep_hop and not self._hop_dung():
            thieu.append("các chồng hộp chưa xếp đúng")
        elif self.can_xep_hop and self.cam is not None:
            thieu.append("Robo còn cầm một hộp chưa đặt xuống")
        if self.can_thu_hoach and self.da_thu < self.can_thu:
            thieu.append(f"mới thu hoạch {self.da_thu}/{self.can_thu} cây")
        return {"loai": "chua-xong", "thongBao": "Code đã chạy hết nhưng " + ", ".join(thieu) + ".",
                "dong": None, "o": None}


class Robo:
    """Đối tượng `robo` trong code của học sinh."""

    __slots__ = ("_tg",)

    def __init__(self, tg):
        self._tg = tg

    def di_len(self, so_o=1):
        self._tg.di("len", so_o)

    def di_xuong(self, so_o=1):
        self._tg.di("xuong", so_o)

    def di_trai(self, so_o=1):
        self._tg.di("trai", so_o)

    def di_phai(self, so_o=1):
        self._tg.di("phai", so_o)

    def nhat(self):
        self._tg.nhat()

    def nhay(self, huong):
        self._tg.nhay(huong)

    def co_tuong(self, huong):
        return self._tg.co_tuong(huong)

    def co_bay(self, huong):
        return self._tg.co_bay(huong)

    def thay_da_quy(self):
        return self._tg.thay_da_quy()

    def den_dich(self):
        return self._tg.den_dich()

    def doc_bang(self):
        return self._tg.doc_bang()

    def mo_cua(self, ma):
        self._tg.mo_cua(ma)

    def to_mau(self, mau):
        self._tg.to_mau(mau)

    def mau_o(self):
        return self._tg.mau_o()

    def nhac_hop(self):
        self._tg.nhac_hop()

    def dat_hop(self):
        self._tg.dat_hop()

    def xem_hop(self):
        return self._tg.xem_hop()

    def so_hop(self):
        return self._tg.so_hop()

    def dang_cam(self):
        return self._tg.dang_cam()

    def doi(self):
        self._tg.doi()

    def co_quai(self, huong):
        return self._tg.co_quai(huong)

    def gieo(self):
        self._tg.gieo()

    def tuoi(self):
        self._tg.tuoi()

    def thu_hoach(self):
        self._tg.thu_hoach()

    def xem_dat(self):
        return self._tg.xem_dat()

    def __getattr__(self, ten):
        raise KhongCoLenh(f"Robo không biết lệnh robo.{ten}(). Em xem tab \"Lệnh của Robo\" nhé.")

    def __repr__(self):
        return "<Robo>"


def _lenh_sai_la_dung(lop):
    """Lệnh robo.* dùng sai (LoiLenh: hướng lạ, nhấc hộp ở ô trống, gieo ô đã có cây...) thì dừng màn với lỗi, như
    tiến trình con và mọi ngôn ngữ khác: try/except của học sinh không bắt được để dò bản đồ."""
    for ten in LENH:
        ham = getattr(lop, ten)

        def boc(self, *a, _ham=ham):
            try:
                return _ham(self, *a)
            except LoiLenh as e:
                tg = self._tg
                if tg.ket_thuc is None:
                    tg.ket_thuc = {"loai": "loi-chay", "thongBao": str(e), "dong": _dong_hoc_sinh(), "o": None}
                raise _Dung()
        boc.__name__ = ten
        setattr(lop, ten, boc)
    return lop


Robo = _lenh_sai_la_dung(Robo)


class _ManHinh(io.TextIOBase):
    """sys.stdout khi chạy code học sinh: mỗi dòng print thành một sự kiện, hiện đúng lúc Robo chạy tới."""

    def __init__(self, tg):
        super().__init__()
        self.tg, self.dem, self.dang = tg, 0, ""

    def writable(self):
        return True

    def write(self, s):
        self.dang += s
        while "\n" in self.dang:
            dong, self.dang = self.dang.split("\n", 1)
            self._ghi(dong)
        return len(s)

    def _ghi(self, chu):
        self.dem += 1
        if self.dem <= TOI_DA_IN:
            self.tg._ghi("in", chu=chu[:500])
        elif self.dem == TOI_DA_IN + 1:
            self.tg._ghi("in", chu=f"… (chỉ hiện {TOI_DA_IN} dòng in đầu tiên)")

    def xong(self):
        if self.dang:
            self._ghi(self.dang)
            self.dang = ""


# ---------------------------------------------------------------------- kiểm tra trước khi chạy

LOI_CU_PHAP = (
    ("expected ':'", "thiếu dấu hai chấm : ở cuối dòng"),
    ("unexpected indent", "thụt lề thừa: dòng này lùi vào trong mà không cần"),
    ("expected an indented block", "thiếu thụt lề: các lệnh bên trong for, while, if phải lùi vào 4 dấu cách"),
    ("unindent does not match", "thụt lề không khớp với các dòng phía trên"),
    ("was never closed", "mở ngoặc mà chưa đóng"),
    ("unmatched", "thừa dấu đóng ngoặc"),
    ("unterminated string", "chuỗi chưa có dấu nháy đóng"),
    ("invalid character", "có ký tự lạ: em xem dấu nháy, dấu phẩy có bị gõ kiểu tiếng Việt không"),
    ("forgot a comma", "có thể em quên dấu phẩy"),
    ("invalid syntax", "viết chưa đúng cú pháp Python"),
)


def _giai_thich_cu_phap(e):
    goc = e.msg or ""
    for khoa, viet in LOI_CU_PHAP:
        if khoa in goc:
            return f"{viet[0].upper()}{viet[1:]} (Python báo: {goc})."
    return f"Python báo: {goc}."


def _giai_thich_loi(e):
    ten = type(e).__name__
    if isinstance(e, (LoiLenh, KhongCoLenh)):
        return str(e)
    if isinstance(e, NameError):
        return (f"Chưa có tên {getattr(e, 'name', None)!r}: em viết đúng chính tả chưa? "
                f"Python phân biệt chữ hoa, chữ thường. (Python báo: {ten}: {e})")
    if isinstance(e, TypeError):
        return f"Gọi lệnh chưa đúng cách, em xem lại các giá trị trong ngoặc. (Python báo: {ten}: {e})"
    if isinstance(e, RecursionError):
        return "Hàm gọi lại chính nó quá nhiều lần."
    if isinstance(e, EOFError):
        return "Màn chơi không có dữ liệu để input() đọc: em không cần input() ở đây."
    return f"{ten}: {e}"


def _dong_loi(e):
    tb, dong = e.__traceback__, None
    while tb is not None:
        if tb.tb_frame.f_code.co_filename == TEN_FILE:
            dong = tb.tb_lineno
        tb = tb.tb_next
    return dong


def dem_dong(code):
    """Số câu lệnh (for/if/while/def tính 1, cộng các lệnh bên trong): dùng cho sao "Gọn". Đếm câu lệnh chứ không đếm
    dòng, để gộp nhiều lệnh lên một dòng bằng dấu ; không ăn gian được. Code lỗi cú pháp thì đếm dòng."""
    try:
        return sum(isinstance(n, ast.stmt) for n in ast.walk(ast.parse(code)))
    except SyntaxError:
        return sum(1 for d in code.splitlines() if d.strip() and not d.strip().startswith("#"))


def _kiem_cu_phap(cay, duoc_dung):
    """(dòng, tên) của cú pháp chưa mở khoá xuất hiện sớm nhất; None nếu không có."""
    vi_pham = []
    for nut in ast.walk(cay):
        for kieu, ten in NUT_CU_PHAP:
            if isinstance(nut, kieu):
                if ten not in duoc_dung:
                    vi_pham.append((nut.lineno, ten))
                break
    return min(vi_pham) if vi_pham else None


def _canh_bao(cay):
    """robo.di_phai thiếu () : Robo không làm gì (cảm biến thiếu () thì luôn là đúng). Báo trước, vẫn cho chạy."""
    duoc_goi = {id(n.func) for n in ast.walk(cay) if isinstance(n, ast.Call)}
    cb = sorted({n.lineno: n.attr for n in ast.walk(cay)
                 if isinstance(n, ast.Attribute) and isinstance(n.value, ast.Name)
                 and n.value.id == "robo" and id(n) not in duoc_goi}.items())
    return [{"dong": d, "thongBao": f"Dòng {d}: robo.{a} thiếu dấu ngoặc (). Viết robo.{a}() thì Robo mới làm."}
            for d, a in cb[:5]]


# ---------------------------------------------------------------------- chạy

def _builtins_hoc_sinh():
    """Hàm có sẵn cho code học sinh, bỏ exec/eval/compile: chúng chạy được code mà bước kiểm cú pháp không thấy."""
    import builtins
    b = dict(vars(builtins))
    for ten in ("exec", "eval", "compile", "breakpoint", "open"):
        b.pop(ten, None)
    return b


def _kiem_truoc(code, man, tg):
    """Kiểm cú pháp và khoá cú pháp trước khi chạy. Trả (cây, kết quả dừng sớm hoặc None, cảnh báo)."""
    try:
        cay = ast.parse(code, TEN_FILE)
    except SyntaxError as e:
        return None, {"loai": "loi-cu-phap", "thongBao": _giai_thich_cu_phap(e), "dong": e.lineno}, []
    if "cuPhap" in man:
        vp = _kiem_cu_phap(cay, set(man["cuPhap"]))
        if vp:
            dong, ten = vp
            return None, {"loai": "khoa-cu-phap", "dong": dong,
                          "thongBao": f"Màn này chưa dùng được {ten}: Robo chưa có {SACH[ten]}. "
                                      f"Màn này làm được mà không cần {ten}."}, []
    return cay, None, _canh_bao(cay)


def _chay_cung_tien_trinh(tg, cay):
    """Trình duyệt (Pyodide): code học sinh chạy chung tiến trình với luật chơi. Học sinh rành kỹ thuật sửa được trạng
    thái, nhưng kết quả ở đây chỉ để xem; kết quả ghi sao do máy chủ chạy tách tiến trình (_chay_tien_trinh_con)."""
    dem = [0]

    def theo_doi_dong(frame, su_kien, arg):
        if su_kien == "line":
            dem[0] += 1
            if dem[0] > TOI_DA_DONG_CHAY:
                if tg.ket_thuc is None:
                    tg.ket_thuc = {"loai": "qua-lau", "dong": frame.f_lineno, "o": None, "thongBao": QUA_LAU}
                raise _Dung()
        return theo_doi_dong

    def theo_doi(frame, su_kien, arg):
        return theo_doi_dong if frame.f_code.co_filename == TEN_FILE else None

    man_hinh = _ManHinh(tg)
    cu_out, cu_in, cu_trace = sys.stdout, sys.stdin, sys.gettrace()
    sys.stdout, sys.stdin = man_hinh, io.StringIO("")
    sys.settrace(theo_doi)
    try:
        exec(compile(cay, TEN_FILE, "exec"), {"__name__": "__main__", "__builtins__": _builtins_hoc_sinh(), "robo": Robo(tg)})
    except (_Dung, SystemExit):
        pass
    except BaseException as e:  # lỗi trong code học sinh
        if tg.ket_thuc is None:
            tg.ket_thuc = {"loai": "loi-chay", "thongBao": _giai_thich_loi(e), "dong": _dong_loi(e), "o": None}
    finally:
        sys.settrace(cu_trace)
        man_hinh.xong()
        sys.stdout, sys.stdin = cu_out, cu_in


QUA_LAU = "Code chạy quá lâu mà Robo không đi thêm: có thể vòng lặp không bao giờ dừng."

# Tiến trình con chạy code học sinh trên máy chủ. Nó KHÔNG có bản đồ, không biết luật thắng thua: mỗi lệnh robo.* gửi
# một dòng JSON {"goi", "doi", "dong"} cho tiến trình luật chơi rồi chờ trả lời. Code học sinh có sửa gì trong tiến trình
# con, hay ghi linh tinh ra ống dẫn, cũng chỉ thành lệnh sai hoặc lỗi: không thể tự xử thắng.
_CON = r"""
import builtins, json, sys
TEN_FILE = "bai.py"
_ra, _vao = sys.stdout.buffer, sys.stdin.buffer
def _gui(o):
    _ra.write((json.dumps(o, ensure_ascii=False) + "\n").encode("utf-8")); _ra.flush()
def _nhan():
    d = _vao.readline()
    if not d:
        raise SystemExit
    return json.loads(d)
class _Dung(BaseException): pass
class LoiLenh(ValueError): pass
class KhongCoLenh(AttributeError): pass
def _dong():
    f = sys._getframe(1)
    while f is not None and f.f_code.co_filename != TEN_FILE:
        f = f.f_back
    return f.f_lineno if f is not None else None
def _goi(ten, *doi):
    _gui({"goi": ten, "doi": list(doi), "dong": _dong()})
    r = _nhan()
    if r.get("dung"):
        raise _Dung()
    if "loi" in r:
        raise LoiLenh(r["loi"])
    return r.get("tra")
class Robo:
    __slots__ = ()
    def __getattr__(self, ten):
        raise KhongCoLenh(f"Robo không biết lệnh robo.{ten}(). Em xem tab \"Lệnh của Robo\" nhé.")
    def __repr__(self):
        return "<Robo>"
for _t in LENH:
    setattr(Robo, _t, (lambda t: lambda self, *a: _goi(t, *a))(_t))
class _ManHinh:
    def __init__(self): self.dang = ""
    def write(self, s):
        self.dang += str(s)
        while "\n" in self.dang:
            d, self.dang = self.dang.split("\n", 1)
            _gui({"in": d[:500], "dong": _dong()})
        return len(s)
    def flush(self): pass
dem = [0]
def _theo_doi_dong(frame, su_kien, arg):
    if su_kien == "line":
        dem[0] += 1
        if dem[0] > TOI_DA_DONG_CHAY:
            _gui({"het": True, "kieu": "qua-lau", "dong": frame.f_lineno})
            raise SystemExit
    return _theo_doi_dong
def _theo_doi(frame, su_kien, arg):
    return _theo_doi_dong if frame.f_code.co_filename == TEN_FILE else None
code = _nhan()["code"]
b = dict(vars(builtins))
for _t in ("exec", "eval", "compile", "breakpoint", "open"):
    b.pop(_t, None)
mh = _ManHinh()
sys.stdout = mh
sys.stdin = __import__("io").StringIO("")
ket = {"het": True}
try:
    sys.settrace(_theo_doi)
    exec(compile(code, TEN_FILE, "exec"), {"__name__": "__main__", "__builtins__": b, "robo": Robo()})
except (_Dung, SystemExit):
    pass
except BaseException as e:
    tb, dong = e.__traceback__, None
    while tb is not None:
        if tb.tb_frame.f_code.co_filename == TEN_FILE:
            dong = tb.tb_lineno
        tb = tb.tb_next
    ket = {"het": True, "kieu": "loi-chay", "ten": type(e).__name__, "chu": str(e), "name": getattr(e, "name", None), "dong": dong}
finally:
    sys.settrace(None)
if mh.dang:
    _gui({"in": mh.dang[:500], "dong": None})
_gui(ket)
"""


def _bang_lenh(tg):
    """Tên lệnh robo.* → hàm của luật chơi (tiến trình con gửi tên lệnh và đối số)."""
    return {"di_len": lambda *a: tg.di("len", *a), "di_xuong": lambda *a: tg.di("xuong", *a),
            "di_trai": lambda *a: tg.di("trai", *a), "di_phai": lambda *a: tg.di("phai", *a),
            **{ten: getattr(tg, ten) for ten in LENH if not ten.startswith("di_")}}


def _giai_thich_loi_con(m):
    """Lỗi tiến trình con báo (tên lớp + nội dung) → lời giải thích như _giai_thich_loi."""
    ten, chu = str(m.get("ten")), str(m.get("chu"))
    if ten in ("LoiLenh", "KhongCoLenh"):
        return chu
    if ten in ("NameError", "UnboundLocalError"):
        return (f"Chưa có tên {m.get('name')!r}: em viết đúng chính tả chưa? "
                f"Python phân biệt chữ hoa, chữ thường. (Python báo: {ten}: {chu})")
    if ten == "TypeError":
        return f"Gọi lệnh chưa đúng cách, em xem lại các giá trị trong ngoặc. (Python báo: {ten}: {chu})"
    if ten == "RecursionError":
        return "Hàm gọi lại chính nó quá nhiều lần."
    if ten == "EOFError":
        return "Màn chơi không có dữ liệu để input() đọc: em không cần input() ở đây."
    return f"{ten}: {chu}"


def _chay_tien_trinh_con(tg, code, han):
    """Máy chủ: code học sinh chạy ở tiến trình con (_CON), luật chơi ở đây giữ bản đồ và tự quyết thắng thua.
    han: thời điểm (time.monotonic) phải xong; quá hạn thì dừng tiến trình con, tính "qua-lau"."""
    import os
    import select
    import subprocess
    import time
    lenh = _bang_lenh(tg)
    nguon = f"LENH = {list(LENH)!r}\nTOI_DA_DONG_CHAY = {TOI_DA_DONG_CHAY}\n" + _CON
    p = subprocess.Popen([sys.executable, "-I", "-c", nguon], stdin=subprocess.PIPE, stdout=subprocess.PIPE,
                         stderr=subprocess.DEVNULL, close_fds=True)
    so_in = 0

    def tra(o):
        try:
            p.stdin.write((json.dumps(o, ensure_ascii=False) + "\n").encode("utf-8"))
            p.stdin.flush()
        except (BrokenPipeError, OSError):
            pass

    try:
        tra({"code": code})
        dem, xong = b"", False
        while not xong and tg.ket_thuc is None:
            con = han - time.monotonic()
            if con <= 0:
                tg.ket_thuc = {"loai": "qua-lau", "dong": tg.dong_ngoai, "o": None, "thongBao": QUA_LAU}
                break
            if not select.select([p.stdout], [], [], con)[0]:
                continue
            khoi = os.read(p.stdout.fileno(), 65536)
            if not khoi:
                break   # tiến trình con kết thúc (kể cả os._exit giữa chừng): xét thắng thua theo trạng thái hiện có
            dem += khoi
            while b"\n" in dem and not xong and tg.ket_thuc is None:
                dong, dem = dem.split(b"\n", 1)
                try:
                    m = json.loads(dong.decode("utf-8"))
                    if not isinstance(m, dict):
                        raise ValueError
                except ValueError:
                    tg.ket_thuc = {"loai": "loi-chay", "dong": None, "o": None,
                                   "thongBao": "Code ghi linh tinh vào kênh lệnh của Robo nên bị dừng."}
                    break
                tg.dong_ngoai = m.get("dong") if isinstance(m.get("dong"), int) else None
                if "goi" in m:
                    ham = lenh.get(m["goi"]) if isinstance(m["goi"], str) else None
                    doi = m.get("doi") if isinstance(m.get("doi"), list) else []
                    try:
                        if ham is None:
                            raise KhongCoLenh(f"Robo không biết lệnh robo.{m['goi']}().")
                        tra({"tra": ham(*doi)})
                    except _Dung:
                        tra({"dung": True})
                    except (LoiLenh, KhongCoLenh) as e:
                        # lệnh dùng sai: dừng màn (như mọi ngôn ngữ), không để try/except dò bản đồ
                        tg.ket_thuc = {"loai": "loi-chay", "dong": tg.dong_ngoai, "o": None, "thongBao": str(e)}
                        tra({"dung": True})
                    except TypeError as e:
                        tra({"loi": f"Gọi lệnh chưa đúng cách, em xem lại các giá trị trong ngoặc. (Python báo: {e})"})
                elif "in" in m:
                    so_in += 1
                    if so_in <= TOI_DA_IN:
                        tg._ghi("in", chu=str(m["in"])[:500])
                    elif so_in == TOI_DA_IN + 1:
                        tg._ghi("in", chu=f"… (chỉ hiện {TOI_DA_IN} dòng in đầu tiên)")
                elif m.get("het"):
                    xong = True
                    if m.get("kieu") == "qua-lau":
                        tg.ket_thuc = {"loai": "qua-lau", "dong": tg.dong_ngoai, "o": None, "thongBao": QUA_LAU}
                    elif m.get("kieu") == "loi-chay":
                        tg.ket_thuc = {"loai": "loi-chay", "dong": tg.dong_ngoai, "o": None, "thongBao": _giai_thich_loi_con(m)}
    finally:
        tg.dong_ngoai = None
        if p.poll() is None:
            p.kill()
        p.wait()


# ---------------------------------------------------------------------- ngôn ngữ khác Python
#
# C++, C, Java, JavaScript, C#, Go: máy chủ biên dịch code học sinh cùng thư viện `robo` của ngôn ngữ đó
# (PhieuLuu/thu-vien/), rồi luật chơi chạy chương trình làm tiến trình con. Thư viện gửi mỗi lệnh robo.* thành một dòng
# JSON {"goi": tên, "doi": [đối số], "dong": số dòng} vào ống dẫn số ROBO_RA (biến môi trường) và đọc trả lời một dòng
# JSON từ ống dẫn ROBO_VAO: {"tra": giá trị} hoặc {"dung": true} (Robo đã thắng/thua/lỗi: chương trình thoát ngay).
# Trước mỗi lệnh thư viện xả stdout, để dòng in ra hiện đúng lúc. stdout của chương trình là màn hình (print), stderr
# là lỗi khi chạy. Như Python: chương trình không có bản đồ, không quyết thắng thua, không biết nonce.

NGON_NGU_KHAC = ("cpp", "c", "java", "javascript", "csharp", "go")
TEN_NGON_NGU = {"python": "Python", "cpp": "C++", "c": "C", "java": "Java", "javascript": "JavaScript",
                "csharp": "C#", "go": "Go"}
TEP_CODE = {"cpp": "main.cpp", "c": "main.c", "java": "Main.java", "javascript": "main.js", "csharp": "main.cs",
            "go": "main.go"}

# Từ đứng trước "(" mà không phải tên hàm đang khai báo (đầu if/for/while..., lời gọi đặc biệt).
_KHONG_PHAI_TEN_HAM = {"if", "for", "while", "switch", "catch", "foreach", "using", "lock", "fixed", "sizeof",
                       "return", "new", "else", "do", "case", "throw", "await", "typeof", "nameof", "delete",
                       "decltype", "alignof", "synchronized", "when", "constexpr", "function", "checked",
                       "unchecked", "default", "noexcept", "static_assert", "assert"}
# Hàm nhận một hàm khác rồi gọi lặp lại: dùng được thay vòng lặp (tính là for). Hàm thường (find, sort, Max...) không tính,
# như sorted(), max(), s.find() của Python.
_HAM_LAP = {"forEach", "ForEach", "for_each", "for_each_n", "map", "Select", "SelectMany", "transform", "reduce",
            "reduceRight", "filter", "every", "some", "Aggregate", "All", "Any", "Where", "generate", "generate_n",
            "IntStream", "stream", "flatMap", "findIndex", "findLast", "findLastIndex", "removeIf", "replaceAll",
            "computeIfAbsent", "TrueForAll", "count_if", "all_of", "any_of", "none_of", "find_if",
            "find_if_not", "remove_if", "copy_if", "TakeWhile", "SkipWhile", "iterate", "setInterval"}
# Không bao giờ được dùng trong code Robo: chạy code ẩn (chuỗi thành code, chương trình khác), nên khoá cú pháp và sao Gọn
# không còn nghĩa. Tên → lời giải thích.
_CAM = {
    "javascript": {"eval", "Function", "require", "import", "constructor", "Reflect", "globalThis", "process", "vm",
                   "WebAssembly", "Worker", "setTimeout", "setImmediate", "queueMicrotask", "Proxy", "module",
                   "__proto__", "prototype", "Deno", "Bun"},
    "cpp": {"system", "popen", "fork", "vfork", "execl", "execlp", "execle", "execv", "execvp", "execve", "execvpe",
            "posix_spawn", "posix_spawnp", "dlopen", "dlsym", "syscall", "asm", "__asm__", "__asm", "ptrace", "mmap",
            "mprotect", "clone"},
    "java": {"Runtime", "ProcessBuilder", "ToolProvider", "ScriptEngineManager", "ScriptEngine", "ClassLoader",
             "forName", "reflect", "MethodHandles", "getDeclaredMethod", "getMethod", "getDeclaredField",
             "setAccessible", "loadLibrary", "Unsafe", "invoke", "JavaCompiler", "ProcessHandle"},
    "csharp": {"Process", "ProcessStartInfo", "Assembly", "Activator", "Reflection", "Emit", "DynamicMethod",
               "CSharpScript", "AppDomain", "NativeLibrary", "DllImport", "LibraryImport", "unsafe", "Marshal",
               "GetMethod", "InvokeMember", "Expression", "Compile", "fixed", "stackalloc", "UnsafeAccessor",
               "ModuleInitializer"},
    "go": {"StartProcess", "ForkExec", "Exec", "Syscall", "RawSyscall", "linkname"},
}
_CAM["c"] = _CAM["cpp"]
_GO_CAM_IMPORT = {"os/exec", "syscall", "unsafe", "plugin", "C", "reflect", "runtime/cgo", "os/signal",
                  "golang.org/x/sys/unix", "runtime/debug"}
_NOI_TIEP = {",", "+", "-", "*", "/", "%", "=", "&&", "||", ".", "(", "[", "?", ":", "=>", "==", "!=", "<", ">",
             "<=", ">=", "+=", "-=", "*=", "/=", "%=", "&", "|", "^", "!", "{", ":=", "<<", ">>", "===", "!==", "??"}
_DONG_SAU_NOI = {".", "?.", ")", "]", "&&", "||", "+", "?", ":", "-", "*", "/", "%", "==", "===", "!=", "!==", "<",
                 ">", "<=", ">=", "|", "&", "^", "??", ","}
_DAU = ("<<=", ">>=", "===", "!==", "&&", "||", "->", "=>", "::", "++", "--", "==", "!=", "<=", ">=", "+=", "-=",
        "*=", "/=", "%=", "&=", "|=", "^=", "??", "?.", ":=", "<<", ">>")
_KHAI_BAO = ("class", "struct", "namespace", "package", "import", "using", "interface", "enum", "record", "union",
             "type", "module", "export")
_BO_TU = ("public", "private", "protected", "static", "final", "internal", "async", "export", "const", "inline",
          "unsafe", "sealed", "partial", "readonly", "constexpr", "virtual", "override", "extern", "abstract")


def _cuoi_ngoac_nhon(code, i):
    """code[i] là "{" mở một đoạn code trong chuỗi (JS `${`, C# $"{"): vị trí "}" đóng nó."""
    sau, j, n = 0, i, len(code)
    while j < n:
        c = code[j]
        if c in "\"'`":
            q, j = c, j + 1
            while j < n and code[j] != q:
                j += 2 if code[j] == "\\" else 1
        elif c == "{":
            sau += 1
        elif c == "}":
            sau -= 1
            if sau == 0:
                return j
        j += 1
    return n - 1


def _tach_tu(code, ngon_ngu, dong_dau=1):
    """Tách code (không phải Python) thành [(chữ, dòng)]: bỏ chú thích; chuỗi, ký tự thành một từ "\"s\"" (phần code
    trong chuỗi `${...}` của JS, $"{...}" của C# vẫn được tách, trong ngoặc); dòng chỉ thị (#include, #define, #:...) thành
    một từ "#include", "#define"...; mỗi cuối dòng thêm từ "\n" (Go, JS dùng xuống dòng để hết câu lệnh)."""
    tu, i, n, dong = [], 0, len(code), dong_dau
    dau_dong = True
    while i < n:
        ch = code[i]
        if ch == "\n":
            tu.append(("\n", dong))
            dong += 1
            i += 1
            dau_dong = True
            continue
        if ch in " \t\r\f\v":
            i += 1
            continue
        if dau_dong and ch == "#" and ngon_ngu in ("cpp", "c", "csharp"):   # #include, #define, #region, #:...
            j = i + 1
            while j < n and code[j] in " \t":
                j += 1
            k = j
            while k < n and (code[k].isalnum() or code[k] in "_:!"):
                k += 1
            tu.append(("#" + code[j:k], dong))
            while i < n and code[i] != "\n":
                if code[i] == "\\" and i + 1 < n and code[i + 1] == "\n":
                    dong += 1
                    i += 1
                i += 1
            continue
        dau_dong = False
        if code.startswith("//", i):
            while i < n and code[i] != "\n":
                i += 1
            continue
        if code.startswith("/*", i):
            j = code.find("*/", i + 2)
            j = n if j < 0 else j + 2
            dong += code.count("\n", i, j)
            i = j
            continue
        # raw string C++: R"phân_cách(...)phân_cách"
        if ngon_ngu == "cpp" and ch in "RuUL8":
            m = None
            for tien in ("u8R", "LR", "uR", "UR", "R"):
                if code.startswith(tien + '"', i) and (i == 0 or not (code[i - 1].isalnum() or code[i - 1] == "_")):
                    m = tien
                    break
            if m:
                j = i + len(m) + 1
                k = code.find("(", j)
                delim = code[j:k] if k >= 0 else ""
                het = code.find(")" + delim + '"', k + 1) if k >= 0 else -1
                het = n if het < 0 else het + len(delim) + 2
                tu.append(('"s"', dong))
                dong += code.count("\n", i, het)
                i = het
                continue
        # chuỗi nhiều dòng """...""" (C# raw string, Java text block)
        if ngon_ngu in ("csharp", "java") and (code.startswith('"""', i) or (ngon_ngu == "csharp" and code.startswith('$"""', i))):
            bat = i + (1 if code[i] == "$" else 0)
            het = code.find('"""', bat + 3)
            het = n if het < 0 else het + 3
            tu.append(('"s"', dong))
            noi_suy = code[i] == "$"
            if noi_suy:   # $"""...{x}...""": tách phần trong {}
                j = bat + 3
                while j < het - 3:
                    if code[j] == "{" and code[j + 1] != "{":
                        k = _cuoi_ngoac_nhon(code, j)
                        tu.append(("(", dong))
                        tu += _tach_tu(code[j + 1:k], ngon_ngu, dong + code.count("\n", i, j))
                        tu.append((")", dong))
                        j = k
                    j += 1
            dong += code.count("\n", i, het)
            i = het
            continue
        if ch in "\"'`" or (ch in "@$" and i + 1 < n and code[i + 1] in "\"@$"):
            bat_dau, dong_dau_chuoi = i, dong
            while i < n and code[i] in "@$":
                i += 1
            if i >= n:
                break
            q = code[i]
            nguyen_van = (q == "`" and ngon_ngu == "go") or (q == '"' and "@" in code[bat_dau:i])
            noi_suy = (q == "`" and ngon_ngu == "javascript") or (q == '"' and "$" in code[bat_dau:i])
            ben_trong = []
            i += 1
            while i < n and code[i] != q:
                if noi_suy and ((q == "`" and code.startswith("${", i)) or (q == '"' and code[i] == "{")):
                    if q == '"' and code.startswith("{{", i):
                        i += 2
                        continue
                    k = _cuoi_ngoac_nhon(code, i + 1 if q == "`" else i)
                    dau_ma = i + (2 if q == "`" else 1)
                    ben_trong.append(("(", dong))
                    ben_trong += _tach_tu(code[dau_ma:k], ngon_ngu, dong)
                    ben_trong.append((")", dong))
                    dong += code.count("\n", i, k)
                    i = k + 1
                    continue
                if code[i] == "\\" and not nguyen_van:
                    i += 1
                elif code[i] == "\n":
                    dong += 1
                    if not (nguyen_van or q == "`"):
                        break
                i += 1
            i += 1
            tu.append(('"s"', dong_dau_chuoi))
            if ben_trong:
                tu.append(("+", dong_dau_chuoi))
                tu += ben_trong
            continue
        if ch.isalpha() or ch == "_":
            j = i
            while j < n and (code[j].isalnum() or code[j] == "_"):
                j += 1
            tu.append((code[i:j], dong))
            i = j
            continue
        if ch.isdigit():
            j = i
            while j < n and (code[j].isalnum() or code[j] in "._'"):
                j += 1
            tu.append((code[i:j], dong))
            i = j
            continue
        for d in _DAU:
            if code.startswith(d, i):
                tu.append((d, dong))
                i += len(d)
                break
        else:
            tu.append((ch, dong))
            i += 1
    return tu


def _tim_dong_ngoac(tu, i):
    """tu[i] là "(" / "[" / "{": vị trí dấu đóng tương ứng (hết code thì len(tu))."""
    mo, dong = tu[i][0], {"(": ")", "[": "]", "{": "}"}[tu[i][0]]
    sau = 0
    for j in range(i, len(tu)):
        if tu[j][0] == mo:
            sau += 1
        elif tu[j][0] == dong:
            sau -= 1
            if sau == 0:
                return j
    return len(tu)


def _ten_ham_chinh(ngon_ngu):
    """Hàm chạy chương trình (không tính là hàm tự viết). JS, C# (câu lệnh top-level) không có."""
    return {"c": {"main"}, "cpp": {"main"}, "java": {"main"}, "csharp": {"Main"}, "go": {"main"}}.get(ngon_ngu, set())


def _tu_truoc(tu, k):
    """Từ đứng trước tu[k] (bỏ qua xuống dòng)."""
    k -= 1
    while k >= 0 and tu[k][0] == "\n":
        k -= 1
    return tu[k][0] if k >= 0 else ""


def _tu_sau(tu, k):
    k += 1
    while k < len(tu) and tu[k][0] == "\n":
        k += 1
    return (tu[k][0], k) if k < len(tu) else ("", k)


def _dinh_nghia_ham(tu, i, ngon_ngu):
    """tu[i] là ")" đứng trước thân hàm "{" (hoặc "=>" ở C#): tên hàm nếu đây là chỗ khai báo hàm, None nếu là đầu
    if/for/while hay lời gọi."""
    sau = 0
    for j in range(i, -1, -1):
        if tu[j][0] == ")":
            sau += 1
        elif tu[j][0] == "(":
            sau -= 1
            if sau == 0:
                break
    else:
        return None
    if j < 1:
        return None
    ten = _tu_truoc(tu, j)
    k = j - 1
    while k >= 0 and tu[k][0] == "\n":
        k -= 1
    truoc = _tu_truoc(tu, k)
    if not ten or not (ten[0].isalpha() or ten[0] == "_") or ten in _KHONG_PHAI_TEN_HAM:
        return None
    if truoc in (".", "=", "(", ",", "return", "new", "case", ":", "?", "!", "+", "-", "&&", "||", "throw", "await",
                 "<<", ">>", "??", "=>", "->", "else", "&", "|", "*=", "+=", "-="):
        return None   # lời gọi (vd `if (robo.co_tuong("phai")) {` đã bị loại vì tên là "if")
    # Sau tên kiểu (int di(...), void Di(...), static ...), hoặc đầu câu lệnh (hàm khởi tạo, phương thức của class JS):
    # một lời gọi không bao giờ có "{" ngay sau dấu ")".
    return ten


def _toan_tu_ba_ngoi(tu, k):
    """tu[k] là "?": có ":" đi kèm trước khi hết câu lệnh (a ? b : c), không phải kiểu nullable (int? x)."""
    sau = 0
    for j in range(k + 1, len(tu)):
        t = tu[j][0]
        if t in ("(", "[", "{"):
            sau += 1
        elif t in (")", "]", "}"):
            sau -= 1
            if sau < 0:
                return False
        elif sau == 0 and t in (";", "=", ","):
            return False
        elif sau == 0 and t == ":":
            return True
    return False


def phan_tich(code, ngon_ngu):
    """Code ngôn ngữ khác Python → (số câu lệnh, [(dòng, cú pháp)]) với cú pháp là "if", "for", "while", "def" (bị khoá
    nếu màn chưa mở) hoặc "cam:<tên>" (không bao giờ được dùng: chạy code ẩn, chỉ thị biên dịch lạ).
    Đếm như Python: mỗi câu lệnh 1; if/else if/for/while/do/switch/khai báo hàm tính 1 cộng các lệnh bên trong; else,
    khai báo class, #include, import, main(), `return 0;` cuối main, dòng tạo robo, `break;` trong switch không tính.
    Ngưỡng sao Gọn của mỗi ngôn ngữ lấy từ lời giải mẫu ngôn ngữ đó, đếm bằng chính hàm này."""
    import re
    tu = _tach_tu(code, ngon_ngu)
    xuong_dong = ngon_ngu in ("go", "javascript")
    gap = []   # (dòng, cú pháp)
    chinh = _ten_ham_chinh(ngon_ngu)
    cam = _CAM.get(ngon_ngu, set())

    # ---- chỉ thị biên dịch, thư viện cấm
    if ngon_ngu == "go":
        for m in re.finditer(r'\bimport\s*(\([^)]*\)|[\w.]*\s*"[^"]*")', code):
            for goi in re.findall(r'"([^"]*)"', m.group(1)):
                if goi in _GO_CAM_IMPORT or goi.startswith(("golang.org/", "github.com/")):
                    gap.append((code.count("\n", 0, m.start()) + 1, f"cam:import \"{goi}\""))
        for m in re.finditer(r"//\s*go:|//\s*#cgo|/\*\s*#cgo", code):
            gap.append((code.count("\n", 0, m.start()) + 1, "cam://go:"))
    for t, d in tu:
        if not t.startswith("#") or len(t) < 1:
            continue
        if ngon_ngu in ("c", "cpp") and t != "#include":
            gap.append((d, f"cam:{t}"))
        if ngon_ngu == "csharp" and (t.startswith("#:") or t.startswith("#!") or t in ("#", "#line", "#pragma")):
            gap.append((d, f"cam:{t}"))
    if ngon_ngu in ("c", "cpp"):
        for so, dong_code in enumerate(code.splitlines(), 1):
            m = re.match(r'\s*#\s*include\s*(.*)$', dong_code)
            if m and not re.fullmatch(r'<[A-Za-z0-9_+./-]+>\s*(//.*)?|"robo\.h"\s*(//.*)?', m.group(1).strip()) or (m and ".." in m.group(1)):
                gap.append((so, "cam:#include"))

    # ---- khoá cú pháp: ngoặc nhọn nào là switch biểu thức (C#), để "=>" trong đó không tính là hàm
    loai_ngoac = []
    ngoac_cua = {}
    for k, (t, d) in enumerate(tu):
        if t == "{":
            loai_ngoac.append("switch" if _tu_truoc(tu, k) == "switch" else "khac")
        elif t == "}" and loai_ngoac:
            loai_ngoac.pop()
        ngoac_cua[k] = loai_ngoac[-1] if loai_ngoac else ""
    for k, (t, d) in enumerate(tu):
        if t == "\n" or t.startswith("#"):
            continue
        sau, k_sau = _tu_sau(tu, k)
        truoc = _tu_truoc(tu, k)
        if t in cam:
            gap.append((d, f"cam:{t}"))
            continue
        if t in ("if", "switch", "&&", "||", "??", "?.", "select") or (t in ("and", "or") and ngon_ngu in ("c", "cpp")):
            gap.append((d, "if"))
        elif t == "?":
            if not (ngon_ngu == "java" and truoc == "<") and _toan_tu_ba_ngoi(tu, k):
                gap.append((d, "if"))
        elif t in ("for", "foreach"):
            gap.append((d, "for"))
        elif t in ("while", "do", "goto"):
            gap.append((d, "while"))
        elif t in _HAM_LAP and sau == "(" and truoc in (".", "::", "", "\n", ";", "{", "(", "=", ","):
            gap.append((d, "for"))
        elif t == "=>":
            if ngoac_cua.get(k) != "switch":
                gap.append((d, "def"))
        elif t == "function":
            gap.append((d, "def"))
        elif t == "->" and ngon_ngu == "java":
            j = k - 1
            while j >= 0 and tu[j][0] not in (";", "{", "}", ":"):
                j -= 1
            dau, _ = _tu_sau(tu, j)
            if dau not in ("case", "default"):
                gap.append((d, "def"))
        elif t == "func" and ngon_ngu == "go":
            if not (sau == "main" and _tu_sau(tu, k_sau)[0] == "("):
                gap.append((d, "def"))
        elif t == "[" and ngon_ngu == "cpp" and truoc in ("=", "(", ",", "return", "", ";", "{", "}"):
            j = _tim_dong_ngoac(tu, k)
            if _tu_sau(tu, j)[0] in ("(", "{", "mutable"):
                gap.append((d, "def"))   # lambda [](...) {...}
        elif t == ")" and ngon_ngu != "go":
            j = k_sau
            while j < len(tu) and tu[j][0] in ("const", "noexcept", "override", "final", "\n"):
                j += 1
            if j < len(tu) and tu[j][0] == "throws":
                while j < len(tu) and tu[j][0] != "{":
                    j += 1
            if j < len(tu) and tu[j][0] in ("{", "=>"):
                ten = _dinh_nghia_ham(tu, k, ngon_ngu)
                if ten is not None and ten not in chinh:
                    gap.append((d, "def"))
        elif t in chinh and sau == "(" and ngon_ngu in ("c", "cpp", "java", "go") and truoc not in (
                "int", "void", "static", "signed", "unsigned", "func"):
            gap.append((d, "while"))   # gọi lại main(): cũng là lặp

    # ---- đếm câu lệnh: cắt thành từng đoạn ở ; { } (và xuống dòng với Go, JS), mỗi đoạn có chữ là một câu lệnh.
    # Ngoặc nhọn của giá trị ({1, 2, 3}, []int{...}, new int[] {...}, object JS) nằm trong câu lệnh, không cắt.
    doan = []          # (các từ, bỏ_qua)
    dang, sau = [], 0
    khoi = []          # loại khối đang mở: "lit" (ngoặc giá trị), "do", "switch", "enum", "khac"
    cho_while = [False]

    luu_ngoai = []     # thân hàm nằm trong biểu thức (lambda, () => {...}): câu lệnh bên ngoài đang dở

    def them(ds, bo=False):
        if not ds:
            return
        bo_while = cho_while[0] and ds[0] == "while"
        cho_while[0] = False
        trong_switch = bool(khoi) and khoi[-1] == "switch" and ds == ["break"]
        trong_enum = bool(khoi) and khoi[-1] == "enum"
        # `return 0;` trong main (kết thúc chương trình) không tính, như Python không cần viết
        cuoi_main = ds == ["return", "0"] and "main" in khoi and "fn" not in khoi[khoi.index("main"):]
        doan.append((ds, bo or bo_while or trong_switch or trong_enum or cuoi_main))

    def la_gia_tri(ds):
        truoc = ds[-1] if ds else ""
        if ngon_ngu == "go" and ds and next((x for x in ds if x not in _BO_TU), "") in (
                "for", "if", "switch", "func", "else", "select", "go", "defer"):
            return False   # for _, x := range a[1:] {   if a[i] > 0 {   : khối lệnh
        if truoc in ("=", ",", "return", ":", "?", "<<", "+", "[", "(", ":=", "==", "&&", "||", "!", "]", "yield"):
            return True
        if not ds or not (truoc[0].isalpha() or truoc[0] == "_" or truoc == ">"):
            return False
        dau = next((x for x in ds if x not in _BO_TU), "")
        if not dau:
            return False   # static { ... } (khối khởi tạo của Java/C#): khối lệnh
        if ngon_ngu == "go":
            return dau not in ("for", "if", "switch", "func", "else", "select", "go", "defer", "type") and truoc != "struct" and truoc != "interface"
        return dau not in _KHAI_BAO + ("else", "do", "try", "finally", "switch", "static", "get", "set", "init", "unsafe",
                                       "checked", "unchecked", "lock", "using", "fixed") and ")" not in ds

    k = 0
    while k < len(tu):
        t = tu[k][0]
        if t.startswith("#"):
            k += 1
            continue
        if t in ("(", "["):
            sau += 1
            dang.append(t)
        elif t in (")", "]"):
            sau = max(0, sau - 1)
            dang.append(t)
            # if (...) lệnh;  for (...) lệnh;  không ngoặc nhọn: đầu điều khiển là một câu lệnh riêng (Go luôn có {}).
            if sau == 0 and ngon_ngu != "go" and dang:
                dau = dang[1] if dang[0] == "else" and len(dang) > 1 else dang[0]
                bat = 1 if dang[0] != "else" else 2
                if dau in ("if", "for", "while", "foreach", "switch") and len(dang) > bat and dang[bat] == "(" \
                        and _tim_dong_ngoac(dang, bat) == len(dang) - 1:
                    mo, _ = _tu_sau(tu, k)
                    if mo not in ("{", ";", ""):
                        them(dang)
                        dang = []
        elif t == "{" and sau > 0 and dang and dang[-1] in ("=>", ")", "->"):
            # thân hàm trong biểu thức: (() => { ... })(), a.forEach(x => { ... }), [&](int x) { ... }
            luu_ngoai.append((dang + [t], sau))
            dang, sau = [], 0
            khoi.append("fn")
        elif t == "{":
            if sau > 0 or la_gia_tri(dang):
                sau += 1
                khoi.append("lit")
                dang.append(t)
            else:
                dau = next((x for x in dang if x not in _BO_TU), "")
                la_main = any(x in chinh for x in dang) and "(" in dang and not any(x in (".", "=") for x in dang)
                loai = "do" if dang[-1:] == ["do"] else "switch" if dau == "switch" else "enum" if dau == "enum" \
                    else "main" if la_main else "khac"
                them(dang)
                dang = []
                khoi.append(loai)
        elif t == "}" and khoi and khoi[-1] == "fn":
            them(dang)
            khoi.pop()
            dang, sau = luu_ngoai.pop()
            dang.append(t)
        elif t == "}":
            if khoi and khoi[-1] == "lit":
                khoi.pop()
                sau = max(0, sau - 1)
                dang.append(t)
            else:
                them(dang)
                dang = []
                if (khoi.pop() if khoi else "") == "do":
                    cho_while[0] = True
        elif t == ";" and sau == 0:
            if ngon_ngu == "go" and dang and dang[0] in ("for", "if", "switch", "else"):
                dang.append(t)   # Go: for i := 0; i < n; i++ {   if x := f(); x > 0 {
            else:
                them(dang)
                dang = []
        elif t == "\n":
            if xuong_dong and sau == 0 and dang and dang[-1] not in _NOI_TIEP:
                tiep, _ = _tu_sau(tu, k)
                if tiep not in _DONG_SAU_NOI:
                    them(dang)
                    dang = []
        else:
            dang.append(t)
            if sau == 0 and t == "else" and ngon_ngu != "go":
                mo, _ = _tu_sau(tu, k)
                if mo not in ("{", "if"):
                    them(dang)
                    dang = []
        k += 1
    them(dang)

    dem = 0
    for chu, bo in doan:
        if bo:
            continue
        c = [x for x in chu if x not in _BO_TU]
        if c and c[0] == "else":
            c = c[1:]
        if not c:
            continue
        dau = c[0]
        if dau in _KHAI_BAO and not (ngon_ngu == "javascript" and dau == "export"):
            continue
        if dau in ("case", "default") and (len(c) <= 3 or c[-1] == ":"):
            continue
        if any(x in chinh for x in c) and "(" in c:
            i_chinh = next(i for i, x in enumerate(c) if x in chinh)
            if i_chinh + 1 < len(c) and c[i_chinh + 1] == "(" and (i_chinh == 0 or c[i_chinh - 1] not in (".", "=", "(", ",")) \
                    and (dau == "func" or i_chinh > 0):
                continue   # int main() {, static void Main(...) {, func main() {
        if "Robo" in c and "robo" in c and ("new" in c or c[0] == "Robo"):
            continue   # static Robo robo = new Robo();  var robo = new Robo();
        dem += 1
    return dem, sorted(set(gap))


def dem_cau_lenh(code, ngon_ngu="python"):
    return dem_dong(code) if ngon_ngu == "python" else phan_tich(code, ngon_ngu)[0]


def kiem_cam(code, ngon_ngu):
    """Lý do code bị từ chối trước cả khi biên dịch (chỉ thị biên dịch lạ, thư viện chạy code ẩn), None nếu được."""
    if ngon_ngu == "python":
        return None
    for dong, ten in phan_tich(code, ngon_ngu)[1]:
        if ten.startswith("cam:"):
            return dong, _loi_cam(ten[4:], ngon_ngu)
    return None


def _loi_cam(ten, ngon_ngu):
    if ten.startswith("#include"):
        return "Màn chơi chỉ cho #include thư viện chuẩn, ví dụ #include <iostream> hay #include <vector>."
    if ten.startswith("#"):
        return f"Màn chơi không dùng chỉ thị {ten} (chỉ dùng #include). Em viết thẳng code ra nhé."
    if ten.startswith("import"):
        return f"Màn chơi không dùng gói {ten[6:].strip()}: chỉ cần các gói chuẩn như fmt, strings, strconv, math, sort."
    if ten.startswith("//go:"):
        return "Màn chơi không dùng chú thích chỉ thị //go: hay #cgo."
    return f"Màn chơi không dùng {ten} trong code điều khiển Robo: Robo chỉ nghe lệnh viết thẳng trong code của em."


def _kiem_truoc_khac(code, man, ngon_ngu):
    """Khoá cú pháp cho ngôn ngữ khác Python (lỗi cú pháp đã do trình biên dịch báo trước đó)."""
    gap = phan_tich(code, ngon_ngu)[1]
    for dong, ten in gap:
        if ten.startswith("cam:"):
            return {"loai": "khoa-cu-phap", "dong": dong, "thongBao": _loi_cam(ten[4:], ngon_ngu)}
    if "cuPhap" not in man:
        return None
    duoc = set(man["cuPhap"])
    for dong, ten in gap:
        if ten not in duoc:
            return {"loai": "khoa-cu-phap", "dong": dong,
                    "thongBao": f"Màn này chưa dùng được {ten}: Robo chưa có {SACH[ten]}. Màn này làm được mà không cần {ten}."
                    + (" (&&, ||, ? : cũng tính là if.)" if ten == "if" else "")
                    + (" (hàm lặp như forEach, map, for_each cũng tính là vòng lặp.)" if ten == "for" else "")
                    + (" (hàm tự viết, lambda, => cũng tính là def.)" if ten == "def" else "")}
    return None


def _dong_loi_khac(loi, ngon_ngu):
    """Dòng code học sinh trong thông báo lỗi khi chạy."""
    import re
    mau = {"java": [r"\(Main\.java:(\d+)\)"], "javascript": [r"main\.js:(\d+)"], "go": [r"main\.go:(\d+)"],
           "csharp": [r"main\.cs:line (\d+)"], "c": [r"main\.c:(\d+)", r"[Dd]òng (\d+)"],
           "cpp": [r"main\.cpp:(\d+)", r"[Dd]òng (\d+)"]}.get(ngon_ngu, [])
    for mu in mau:
        m = re.search(mu, loi)
        if m:
            return int(m.group(1))
    return None


def _giai_thich_loi_khac(loi, ma, ngon_ngu):
    """stderr + mã thoát của chương trình → lời giải thích ngắn cho học sinh."""
    import re
    loi = loi.strip()
    ten = TEN_NGON_NGU.get(ngon_ngu, ngon_ngu)
    dong = [d for d in loi.splitlines() if d.strip()]
    # Thư viện robo tự báo lỗi bằng tiếng Việt (đọc sai kiểu...): hiện nguyên văn.
    if dong and any(ord(c) > 127 for c in dong[0]) and not any(x in dong[0] for x in ("Exception", "Error", "panic")):
        return " ".join(d.strip() for d in dong if not re.match(r"\s*at main\.cs:line", d))[:600]
    chu = " ".join(dong)
    if "division by zero" in chu or "divide by zero" in chu or "DivideByZero" in chu or "ArithmeticException: / by zero" in chu:
        return "Phép chia cho 0." + (f" ({ten} báo: {next((d for d in dong if 'zero' in d), '').strip()[:200]})" if dong else "")
    if "out of bounds" in chu or "out of range" in chu or "IndexOutOfRange" in chu or "IndexOutOfBounds" in chu:
        return f"Truy cập ngoài mảng/danh sách/chuỗi. ({ten} báo: {next((d for d in dong if 'out of' in d or 'Index' in d), '').strip()[:250]})"
    if "StackOverflow" in chu or "Maximum call stack" in chu or "stack overflow" in chu or "goroutine stack exceeds" in chu:
        return "Hàm gọi lại chính nó quá nhiều lần (đệ quy không dừng)."
    if ma is not None and ma < 0:
        so = -ma
        if so in (11, 7):
            return ("Chương trình bị dừng vì đọc/ghi bộ nhớ sai chỗ (thường là truy cập ngoài mảng, hoặc hàm gọi lại chính "
                    f"nó quá nhiều lần). {chu[-300:]}").strip()
        if so == 8:
            return "Chương trình bị dừng vì phép chia cho 0."
        if so in (4, 5):
            return f"Chương trình bị dừng vì một phép tính không hợp lệ (thường là chia cho 0). {chu[-300:]}".strip()
        if so == 9:
            return "Chương trình bị dừng: dùng quá nhiều bộ nhớ hoặc chạy quá lâu."
        if so == 6:
            return f"Chương trình bị dừng (abort). {chu[-300:]}".strip()
        return f"Chương trình bị dừng (tín hiệu {so})."
    if ma == 137:
        return "Chương trình bị dừng: dùng quá nhiều bộ nhớ hoặc chạy quá lâu."
    if "runtime error:" in chu:   # UBSan của C/C++
        return f"Lỗi khi chạy. ({ten} báo: {next((d for d in dong if 'runtime error' in d), '').split('runtime error:')[-1].strip()[:300]})"
    if ngon_ngu == "java":
        dau = next((d for d in dong if "Exception" in d or "Error" in d), dong[0] if dong else "")
        return f"Lỗi khi chạy. (Java báo: {dau.strip()[:400]})"
    if ngon_ngu == "javascript":
        dau = next((d for d in dong if "Error" in d), dong[-1] if dong else "")
        return f"Lỗi khi chạy. (JavaScript báo: {dau.strip()[:400]})"
    if ngon_ngu == "csharp":
        dau = next((d for d in dong if "Exception" in d), dong[0] if dong else "")
        return f"Lỗi khi chạy. (C# báo: {dau.strip()[:400]})"
    if ngon_ngu == "go":
        dau = next((d for d in dong if d.startswith("panic")), dong[0] if dong else "")
        return f"Lỗi khi chạy. (Go báo: {dau.strip()[:400]})"
    if dong:
        return f"Lỗi khi chạy. ({ten} báo: {chu[-400:]})"
    return f"Chương trình dừng với mã lỗi {ma}."


def _chay_tien_trinh_ngoai(tg, lenh_con, han, ngon_ngu):
    """Máy chủ: chạy chương trình đã biên dịch (lenh_con, ví dụ ["./main"]) làm tiến trình con, đọc lệnh robo.* từ ống
    dẫn, trả lời, ghi dòng in ra. Luật chơi ở đây giữ bản đồ và tự quyết thắng thua."""
    import os
    import select
    import subprocess
    import time
    lenh = _bang_lenh(tg)
    con_doc, cha_ghi = os.pipe()     # trả lời: luật chơi → chương trình
    cha_doc, con_ghi = os.pipe()     # lệnh: chương trình → luật chơi
    env = dict(os.environ, ROBO_VAO=str(con_doc), ROBO_RA=str(con_ghi), LANG="C.UTF-8")
    try:
        p = subprocess.Popen(lenh_con, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.PIPE,
                             pass_fds=(con_doc, con_ghi), env=env, close_fds=True, start_new_session=True)
    except OSError as e:
        for f in (con_doc, cha_ghi, cha_doc, con_ghi):
            os.close(f)
        tg.ket_thuc = {"loai": "loi-chay", "dong": None, "o": None, "thongBao": f"Không chạy được chương trình: {e}"}
        return
    os.close(con_doc)
    os.close(con_ghi)
    ra_fd, loi_fd = p.stdout.fileno(), p.stderr.fileno()
    mo = {cha_doc, ra_fd, loi_fd}
    dem_lenh, dem_ra, dem_loi = b"", b"", b""
    loi = b""
    so_in, tong_ra = 0, 0

    def tra(o):
        try:
            os.write(cha_ghi, (json.dumps(o, ensure_ascii=False) + "\n").encode("utf-8"))
        except OSError:
            pass

    def in_dong(chu):
        nonlocal so_in
        so_in += 1
        cu, tg.dong_ngoai = tg.dong_ngoai, None   # dòng in ra không biết số dòng: không tô nhầm dòng lệnh robo trước
        if so_in <= TOI_DA_IN:
            tg._ghi("in", chu=chu[:500])
        elif so_in == TOI_DA_IN + 1:
            tg._ghi("in", chu=f"… (chỉ hiện {TOI_DA_IN} dòng in đầu tiên)")
        tg.dong_ngoai = cu

    def doc_ra(khoi):
        nonlocal dem_ra, tong_ra
        tong_ra += len(khoi)
        dem_ra += khoi
        while b"\n" in dem_ra:
            d, dem_ra = dem_ra.split(b"\n", 1)
            in_dong(d.decode("utf-8", "replace").rstrip("\r"))

    def xu_ly(m):
        tg.dong_ngoai = m.get("dong") if isinstance(m.get("dong"), int) and not isinstance(m.get("dong"), bool) else None
        ham = lenh.get(m.get("goi")) if isinstance(m.get("goi"), str) else None
        doi = m.get("doi") if isinstance(m.get("doi"), list) else []
        try:
            if ham is None:
                raise KhongCoLenh(f"Robo không biết lệnh robo.{m.get('goi')}(). Em xem tab \"Lệnh của Robo\" nhé.")
            tra({"tra": ham(*doi)})
        except _Dung:
            tra({"dung": True})
        except (LoiLenh, KhongCoLenh) as e:
            tg.ket_thuc = {"loai": "loi-chay", "dong": tg.dong_ngoai, "o": None, "thongBao": str(e)}
            tra({"dung": True})
        except TypeError:
            tg.ket_thuc = {"loai": "loi-chay", "dong": tg.dong_ngoai, "o": None,
                           "thongBao": f"Gọi robo.{m.get('goi')}() chưa đúng cách, em xem lại các giá trị trong ngoặc."}
            tra({"dung": True})

    try:
        while mo and tg.ket_thuc is None:
            da_thoat = p.poll() is not None
            con = han - time.monotonic()
            if con <= 0:
                tg.ket_thuc = {"loai": "qua-lau", "dong": tg.dong_ngoai, "o": None, "thongBao": QUA_LAU}
                break
            san = select.select(list(mo), [], [], 0.02 if da_thoat else min(con, 0.2))[0]
            if da_thoat and not san:
                break   # chương trình đã thoát và đã đọc hết những gì nó ghi: tiến trình cháu có giữ ống dẫn cũng thôi
            # stdout trước lệnh: thư viện xả stdout trước khi gửi lệnh, dòng in ra phải hiện trước bước Robo đi.
            for fd in sorted(san, key=lambda f: f != ra_fd):
                khoi = os.read(fd, 65536)
                if not khoi:
                    mo.discard(fd)
                    continue
                if fd == ra_fd:
                    doc_ra(khoi)
                    if tong_ra > 1_000_000:
                        tg.ket_thuc = {"loai": "loi-chay", "dong": tg.dong_ngoai, "o": None,
                                       "thongBao": "Chương trình in ra quá nhiều nên bị dừng."}
                        break
                elif fd == loi_fd:
                    if len(loi) < 20_000:
                        loi += khoi
                else:
                    dem_lenh += khoi
                    while b"\n" in dem_lenh and tg.ket_thuc is None:
                        d, dem_lenh = dem_lenh.split(b"\n", 1)
                        try:
                            m = json.loads(d.decode("utf-8"))
                            if not isinstance(m, dict):
                                raise ValueError
                        except ValueError:
                            tg.ket_thuc = {"loai": "loi-chay", "dong": None, "o": None,
                                           "thongBao": "Code ghi linh tinh vào kênh lệnh của Robo nên bị dừng."}
                            break
                        xu_ly(m)
                    if len(dem_lenh) > 1_000_000:
                        tg.ket_thuc = {"loai": "loi-chay", "dong": None, "o": None,
                                       "thongBao": "Code ghi linh tinh vào kênh lệnh của Robo nên bị dừng."}
        if tg.ket_thuc is not None and tg.ket_thuc["loai"] != "qua-lau":
            # Robo dừng (thắng/thua giữa chừng): chương trình nhận {"dung"} và tự thoát; vẫn đọc nốt dòng in ra
            het = min(han, time.monotonic() + 0.5)
            while ra_fd in mo and time.monotonic() < het:
                if not select.select([ra_fd], [], [], max(0, het - time.monotonic()))[0]:
                    break
                khoi = os.read(ra_fd, 65536)
                if not khoi:
                    break
                doc_ra(khoi)
        if p.poll() is None and tg.ket_thuc is None:
            try:
                p.wait(timeout=max(0.05, han - time.monotonic()))
            except subprocess.TimeoutExpired:
                tg.ket_thuc = {"loai": "qua-lau", "dong": tg.dong_ngoai, "o": None, "thongBao": QUA_LAU}
    finally:
        try:
            os.killpg(p.pid, 9)   # cả các tiến trình chương trình tự tạo ra (fork) trong cùng nhóm
        except OSError:
            pass
        if p.poll() is None:
            p.kill()
        p.wait()
        os.close(cha_ghi)
        os.close(cha_doc)
        p.stdout.close()
        p.stderr.close()
        tg.dong_ngoai = None
    if dem_ra:
        in_dong(dem_ra.decode("utf-8", "replace"))
    if tg.ket_thuc is None and p.returncode != 0:
        chu = loi.decode("utf-8", "replace")
        tg.ket_thuc = {"loai": "loi-chay", "dong": _dong_loi_khac(chu, ngon_ngu), "o": None,
                       "thongBao": _giai_thich_loi_khac(chu, p.returncode, ngon_ngu)}


def chay(code, man, chi_so=0, tach=False, han=None, ngon_ngu="python", lenh_con=None):
    """Chạy code trên bản đồ thứ chi_so của màn. Trả loai (thang, dam-tuong, roi-bay, chua-xong, sai-ma, khoa-lenh,
    khoa-cu-phap, loi-cu-phap, loi-chay, qua-so-buoc, qua-lau), thongBao, dong, o, soBuoc, soDong, suKien.
    tach=True (máy chủ): code học sinh chạy ở tiến trình con, phải xong trước thời điểm han (time.monotonic).
    ngon_ngu khác "python": code đã được biên dịch, lenh_con là lệnh chạy chương trình (luôn tách tiến trình)."""
    import time
    tg = TheGioi(man["banDo"][chi_so], man)
    chung = {"soDong": dem_cau_lenh(code, ngon_ngu), "canhBao": [], "soBuoc": 0, "suKien": [], "o": None}
    if ngon_ngu != "python":
        if ngon_ngu not in NGON_NGU_KHAC or not lenh_con:
            raise ValueError(f"Chưa hỗ trợ ngôn ngữ {ngon_ngu!r}.")
        dung_som = _kiem_truoc_khac(code, man, ngon_ngu)
        if dung_som:
            return {**chung, **dung_som}
        _chay_tien_trinh_ngoai(tg, lenh_con, han if han is not None else time.monotonic() + 3, ngon_ngu)
    else:
        cay, dung_som, canh_bao = _kiem_truoc(code, man, tg)
        if dung_som:
            return {**chung, **dung_som}
        chung["canhBao"] = canh_bao
        if tach:
            _chay_tien_trinh_con(tg, code, han if han is not None else time.monotonic() + 2)
        else:
            _chay_cung_tien_trinh(tg, cay)
    if tg.ket_thuc is None:
        tg.ket_thuc = tg.ket_luan_cuoi()
    return {**chung, **tg.ket_thuc, "soBuoc": tg.so_buoc, "suKien": tg.su_kien}


def nguong_gon(man, ngon_ngu="python"):
    """Số câu lệnh tối đa để được sao Gọn: mỗi ngôn ngữ một ngưỡng (theoNgonNgu.<ngôn ngữ>.gon), lấy từ lời giải mẫu."""
    rieng = ((man.get("theoNgonNgu") or {}).get(ngon_ngu) or {}).get("gon") if ngon_ngu != "python" else None
    return rieng if isinstance(rieng, int) else (man.get("sao") or {}).get("gon", 10 ** 9)


def cham(code, man, tach=False, tong_thoi_gian=2.0, ngon_ngu="python", lenh_con=None):
    """Chạy trên mọi bản đồ của màn (bản đồ 1 là bản đồ mẫu). Ba sao tính riêng: qua (thắng mọi bản đồ),
    gon (số câu lệnh ≤ ngưỡng của ngôn ngữ), nhanh (số bước ≤ buocToiDa ở mọi bản đồ); gon và nhanh chỉ tính khi đã qua.
    tach=True: mỗi bản đồ một tiến trình con, cả màn trong tong_thoi_gian giây (máy chủ cho chạy tối đa vài giây)."""
    import time
    tach = tach or ngon_ngu != "python"
    het = time.monotonic() + tong_thoi_gian
    n = len(man["banDo"])
    cac = []
    for i in range(n):
        han = time.monotonic() + (het - time.monotonic()) / (n - i) if tach else None
        cac.append(chay(code, man, i, tach=tach, han=han, ngon_ngu=ngon_ngu, lenh_con=lenh_con))
    qua = all(k["loai"] == "thang" for k in cac)
    so_dong = dem_cau_lenh(code, ngon_ngu)
    gon = qua and so_dong <= nguong_gon(man, ngon_ngu)
    nhanh = qua and all(k["soBuoc"] <= bd.get("buocToiDa", 10 ** 9) for k, bd in zip(cac, man["banDo"]))
    return {"qua": qua, "gon": gon, "nhanh": nhanh, "soDong": so_dong, "banDo": cac}


def chay_json(code, man_json, chi_so=0):
    return json.dumps(chay(code, json.loads(man_json), int(chi_so)), ensure_ascii=False)


def cham_json(code, man_json):
    return json.dumps(cham(code, json.loads(man_json)), ensure_ascii=False)


def _khong_cho_doc_bo_nho():
    """Linux: tiến trình con (code học sinh) chạy cùng tài khoản với luật chơi. PR_SET_DUMPABLE = 0 thì nó không đọc được
    bộ nhớ luật chơi (/proc/<pid>/mem, ptrace) để lấy nonce hay bản đồ ẩn. Máy khác (macOS khi thử) thì bỏ qua."""
    if not sys.platform.startswith("linux"):
        return
    try:
        import ctypes
        ctypes.CDLL(None, use_errno=True).prctl(4, 0, 0, 0, 0)   # PR_SET_DUMPABLE = 4
    except (OSError, AttributeError):
        pass


def _don_tien_trinh_con():
    """Trong hộp chạy Docker (/.dockerenv): trước khi in kết quả, dừng mọi tiến trình còn sót do chương trình học sinh
    tạo ra (kể cả tự tách nhóm bằng setsid), để không gì ghi chen vào dòng kết quả. Chỉ dừng tiến trình cùng tài khoản,
    trừ chính luật chơi, các tiến trình cha (timeout, docker-init) và tiến trình số 1. Ngoài Docker thì không làm gì."""
    import os
    if not (sys.platform.startswith("linux") and os.path.exists("/.dockerenv")):
        return
    giu, p = {1, os.getpid()}, os.getpid()
    while p > 1:
        try:
            p = int(open(f"/proc/{p}/stat").read().rsplit(")", 1)[1].split()[1])
        except (OSError, ValueError, IndexError):
            break
        giu.add(p)
    so = sorted(int(t) for t in os.listdir("/proc") if t.isdigit())
    giu.update(so[:2])   # tiến trình 1 (docker-init) và tiến trình chính của hộp (sleep infinity): chạy trước mọi thứ khác
    toi = os.getuid()
    for ten in os.listdir("/proc"):
        if ten.isdigit() and int(ten) not in giu:
            try:
                if os.stat(f"/proc/{ten}").st_uid == toi:
                    os.kill(int(ten), 9)
            except OSError:
                pass


def _chinh():
    """Máy chủ, test: đọc yêu cầu từ stdin {"viec", "code", "man", "chiSo", "tach", "gon", "nonce"}.
    "tach": chạy code học sinh ở tiến trình con. "gon": bỏ danh sách sự kiện. "nonce": máy chủ cấp; kết quả in trên một
    dòng riêng bắt đầu bằng nonce, để máy chủ không nhận nhầm dòng do code học sinh tự in ra."""
    _khong_cho_doc_bo_nho()
    yc = json.loads(sys.stdin.buffer.read().decode("utf-8"))
    nonce = str(yc.pop("nonce", ""))
    tach = bool(yc.get("tach"))
    nn = str(yc.get("ngonNgu") or "python")
    lenh_con = yc.get("lenhCon")
    giay = float(yc.get("giay") or 2.0)
    if yc.get("viec") == "cham":
        kq = cham(yc["code"], yc["man"], tach=tach, tong_thoi_gian=giay, ngon_ngu=nn, lenh_con=lenh_con)
    else:
        import time
        kq = chay(yc["code"], yc["man"], yc.get("chiSo", 0), tach=tach, han=time.monotonic() + giay if tach or nn != "python" else None,
                  ngon_ngu=nn, lenh_con=lenh_con)
    if yc.get("gon"):
        for k in kq.get("banDo", [kq]):
            k.pop("suKien", None)
    _don_tien_trinh_con()
    sys.stdout.buffer.write(("\n" + nonce + json.dumps(kq, ensure_ascii=False) + "\n").encode("utf-8"))
    sys.stdout.flush()


if __name__ == "__main__":
    _chinh()
