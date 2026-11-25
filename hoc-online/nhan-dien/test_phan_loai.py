"""Thử luật hợp nhất L0–L4 và chuẩn hoá chữ (không cần mô hình). Chạy: .venv/bin/python -I test_phan_loai.py -v
(cwd = hoc-online/nhan-dien; chạy được cả bằng python3 hệ thống vì không nhập onnxruntime).

(v6) Không còn sidecar: máy chủ HTTP may_chu.py đã xoá, mô hình chạy trên trình duyệt học sinh.
"""
import os
import sys
import unittest

THU_MUC = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, THU_MUC)
import phan_loai  # noqa: E402
from phan_loai import chuan_hoa, dem_tu_ma, quyet_dinh, tim_tu_khoa  # noqa: E402

CH = phan_loai.doc_cau_hinh()
NHAN = CH['nhan']


def xs(**kw):
    """Xác suất CLIP: các nhãn cho trước, phần còn lại chia đều."""
    kw = {k.replace('_', '-'): v for k, v in kw.items()}
    con = [n for n in NHAN if n not in kw]
    du = max(0.0, 1 - sum(kw.values()))
    return {n: kw.get(n, du / len(con) if con else 0) for n in NHAN}


DONG_MA = ['def tinh(a):', 'import math', 'return a + b', 'class HocSinh:', 'print(x)', 'for i in range(3): print(i)', 'const x = 1']


class ChuanHoa(unittest.TestCase):
    def test_bo_dau(self):
        self.assertEqual(chuan_hoa('Liên Quân Mobile'), 'lienquanmobile')
        self.assertEqual(chuan_hoa('Đoạn chat'), 'doanchat')
        self.assertEqual(chuan_hoa('Free-Fire!'), 'freefire')
        self.assertEqual(chuan_hoa('ĐANG HOẠT ĐỘNG'), 'danghoatdong')

    def test_tu_khoa_dinh_lien(self):
        # OCR hay dính chữ / bỏ dấu: so trên từng dòng đã bỏ khoảng trắng.
        self.assertEqual(tim_tu_khoa(['Video de xuat', 'You Tube'], CH).get('video'), ['youtube'])
        self.assertEqual(tim_tu_khoa(['Lien Quan Mobile'], CH).get('game'), ['lienquanmobile'])
        self.assertEqual(tim_tu_khoa(['CODEDREAM - Hoc code'], CH).get('hoc-code'), ['codedream'])
        self.assertEqual(tim_tu_khoa(['bai tap vong lap'], CH), {})

    def test_khong_ghep_qua_dong(self):
        # Cuối dòng này + đầu dòng sau không thành từ khoá / chữ giao diện.
        self.assertEqual(tim_tu_khoa(['Mất 12 ms', 'Team đỏ thắng'], CH), {})
        self.assertEqual(tim_tu_khoa(['You', 'Tube'], CH), {})
        self.assertEqual(phan_loai.tim_giao_dien(['Bây giờ', 'Tay phải'], CH), {})

    def test_tu_khoa_chung_chung_khong_tinh(self):
        # "Bài viết liên quan", "khoá học STEAM", "Python threads" không còn là từ khoá chơi.
        self.assertEqual(tim_tu_khoa(['Bài viết liên quan', 'Khoá học lập trình STEAM', 'Python threads'], CH), {})

    def test_dem_tu_ma(self):
        self.assertEqual(dem_tu_ma(DONG_MA, CH), 7)  # def import return class print print const (for không tính)
        self.assertEqual(dem_tu_ma(['Bài tập: in ra màn hình'], CH), 0)
        self.assertEqual(dem_tu_ma(['printer', 'classic'], CH), 0)  # theo ranh giới từ


class Luat(unittest.TestCase):
    def test_l1_thuong_hieu(self):
        kq = quyet_dinh(xs(code=0.52, hoc_code=0.43), ['CodeDream', 'Bài 3: Vòng lặp'], CH)
        self.assertEqual((kq['nhan'], kq['luat']), ('hoc-code', 'thuong-hieu'))
        self.assertGreaterEqual(kq['doTinCay'], 0.9)
        self.assertEqual(kq['clip'], {'nhan': 'code', 'doTinCay': 0.52})

    def test_l1_khong_ap_khi_clip_la_choi_ro(self):
        # Tab "CodeDream" trên thanh tab khi đang chơi game ở tab khác.
        kq = quyet_dinh(xs(game=0.95), ['codedream'], CH)
        self.assertEqual((kq['nhan'], kq['luat']), ('game', 'clip'))

    def test_l1_ap_khi_clip_choi_yeu(self):
        kq = quyet_dinh(xs(mang_xa_hoi=0.55, code=0.3), ['CodeDream', 'Quên mật khẩu'], CH)
        self.assertEqual((kq['nhan'], kq['luat']), ('hoc-code', 'thuong-hieu'))

    def test_l0_giao_dien_web_hoc_code(self):
        # Trang làm bài có khung chat Robo nên CLIP thấy mạng xã hội rõ; chữ giao diện trong trang thắng.
        dong = ['CodeDream', 'De bai', 'Bai nop', 'Robo tro giang', 'Facebook']
        kq = quyet_dinh(xs(mang_xa_hoi=0.85), dong, CH)
        self.assertEqual((kq['nhan'], kq['luat']), ('hoc-code', 'giao-dien'))
        self.assertIn('debai', kq['ocr']['tuKhoa'])
        # Chỉ một chữ giao diện, không thương hiệu → không đủ.
        self.assertEqual(quyet_dinh(xs(game=0.9), ['De bai'], CH)['nhan'], 'game')

    def test_l0_giao_dien_lop_online(self):
        dong = ['Lớp có bật giám sát AI (camera và màn hình)', 'Giơ tay', 'Rời lớp', 'YouTube']
        kq = quyet_dinh(xs(video=0.7), dong, CH)
        self.assertEqual((kq['nhan'], kq['luat']), ('tai-lieu', 'giao-dien'))

    def test_l0_mot_chu_lop_online_bo_l2(self):
        # Chỉ thấy 1 chữ giao diện lớp online (cửa sổ hẹp, chỉ khung chat): tin nhắn của bạn khác không thành nhãn chơi.
        dong = ['Chat', 'Tuấn: tối nay chơi Liên Quân Mobile không? Xem YouTube đi', 'Gửi cả lớp']
        kq = quyet_dinh(xs(mang_xa_hoi=0.59, video=0.2), dong, CH)
        self.assertNotEqual(kq['luat'], 'tu-khoa')
        self.assertLess(kq['doTinCay'], 0.6)
        # CLIP thấy mạng xã hội rõ nhưng có 1 chữ giao diện lớp online → nhãn giữ, không đủ cảnh báo.
        kq = quyet_dinh(xs(mang_xa_hoi=0.8), ['← Lớp của tôi', 'Tuấn: hi'], CH)
        self.assertEqual((kq['nhan'], kq['luat']), ('mang-xa-hoi', 'clip'))
        self.assertLess(kq['doTinCay'], 0.6)

    def test_l2_tu_khoa_choi_clip_dong_y(self):
        kq = quyet_dinh(xs(code=0.44, video=0.3), ['YouTube', '1,2 Tr lượt xem'], CH)
        self.assertEqual((kq['nhan'], kq['luat']), ('video', 'tu-khoa'))
        self.assertEqual(kq['ocr']['tuKhoa'][:2], ['youtube', 'luotxem'])
        self.assertLess(kq['doTinCay'], 0.6)  # CLIP cao nhất là code: từ khoá một mình không đủ cảnh báo
        # CLIP thấy chơi (nhãn chơi cao nhất, kể cả nhãn chơi khác): từ khoá chỉ rõ nhãn, độ tin cậy ≥ 0,9.
        for x in (xs(video=0.44, code=0.3), xs(game=0.44, video=0.3)):
            kq = quyet_dinh(x, ['YouTube', '1,2 Tr lượt xem'], CH)
            self.assertEqual((kq['nhan'], kq['luat']), ('video', 'tu-khoa'))
            self.assertGreaterEqual(kq['doTinCay'], 0.9)

    def test_l2_top_la_khac(self):
        # Màn hình nền có biểu tượng Roblox / Zalo: CLIP thấy "khác" rõ → không lật thành chơi.
        self.assertEqual(quyet_dinh(xs(khac=0.94, game=0.02), ['ROBLOX', 'Zalo'], CH)['nhan'], 'khac')
        # CLIP cho nhãn chơi ≥ 0,15 nhưng cao nhất vẫn là khác: nhãn chơi theo từ khoá, độ tin cậy dưới ngưỡng cảnh báo.
        kq = quyet_dinh(xs(khac=0.6, mang_xa_hoi=0.2), ['Zalo'], CH)
        self.assertEqual((kq['nhan'], kq['luat']), ('mang-xa-hoi', 'tu-khoa'))
        self.assertLess(kq['doTinCay'], 0.6)

    def test_l2_tu_khoa_yeu_can_tu_khoa_manh(self):
        self.assertNotEqual(quyet_dinh(xs(mang_xa_hoi=0.3, tai_lieu=0.4), ['Nhập tin nhắn…', 'Đang hoạt động'], CH)['luat'], 'tu-khoa')
        kq = quyet_dinh(xs(mang_xa_hoi=0.5, tai_lieu=0.3), ['Messenger', 'Nhập tin nhắn…'], CH)
        self.assertEqual((kq['nhan'], kq['luat']), ('mang-xa-hoi', 'tu-khoa'))
        self.assertGreaterEqual(kq['doTinCay'], 0.9)

    def test_l2_tai_lieu_noi_ve_mang_xa_hoi_khong_bao(self):
        # Bài báo về Facebook / Zalo: CLIP thấy tài liệu, xác suất mạng xã hội thấp → giữ tài liệu (mẫu bẫy của bộ đánh giá).
        kq = quyet_dinh(xs(tai_lieu=0.6, mang_xa_hoi=0.05), ['Cách dùng Facebook an toàn', 'Messenger, Zalo'], CH)
        self.assertEqual((kq['nhan'], kq['luat']), ('tai-lieu', 'clip'))
        kq = quyet_dinh(xs(tai_lieu=0.5, mang_xa_hoi=0.2), ['Messenger'], CH)
        self.assertEqual(kq['nhan'], 'mang-xa-hoi')
        self.assertLess(kq['doTinCay'], 0.6)  # CLIP không thấy chơi: chỉ từ khoá thì không đủ cảnh báo

    def test_l2_clip_khong_dong_y(self):
        # Từ khoá chơi nhưng CLIP thấy code / web học code rõ, xác suất chơi thấp → không gắn nhãn chơi.
        kq = quyet_dinh(xs(hoc_code=0.8, video=0.02), ['YouTube'], CH)
        self.assertEqual(kq['nhan'], 'hoc-code')
        self.assertEqual(kq['luat'], 'clip')

    def test_l2_bi_chan_boi_code_manh(self):
        # Tab "YouTube" trên thanh tab khi đang viết code.
        kq = quyet_dinh(xs(code=0.65, video=0.2), ['YouTube'], CH)
        self.assertEqual(kq['nhan'], 'code')
        kq = quyet_dinh(xs(tai_lieu=0.5, video=0.2), ['YouTube'] + DONG_MA, CH)
        self.assertEqual((kq['nhan'], kq['luat']), ('code', 'tu-ma'))

    def test_l2_nhieu_nhan_choi_lay_xac_suat_lon(self):
        kq = quyet_dinh(xs(game=0.3, video=0.4), ['roblox', 'youtube'], CH)
        self.assertEqual(kq['nhan'], 'video')
        self.assertEqual(kq['ocr']['tuKhoa'][0], 'youtube')

    def test_l3_tu_ma(self):
        kq = quyet_dinh(xs(tai_lieu=0.7), DONG_MA, CH)
        self.assertEqual((kq['nhan'], kq['luat']), ('code', 'tu-ma'))
        # CLIP thấy trò chơi → L3 không lật thành code.
        self.assertEqual(quyet_dinh(xs(game=0.9), DONG_MA, CH)['nhan'], 'game')

    def test_l4_clip_va_clip_yeu(self):
        kq = quyet_dinh(xs(game=0.99), None, CH)
        self.assertEqual((kq['nhan'], kq['luat'], kq['doTinCay']), ('game', 'clip', 0.99))
        self.assertEqual(kq['ocr'], {'tuKhoa': [], 'soDong': 0, 'soTuMa': 0})
        kq = quyet_dinh(xs(video=0.35, code=0.3), [], CH)
        self.assertEqual((kq['nhan'], kq['luat']), ('khac', 'clip-yeu'))
        self.assertEqual(kq['clip']['nhan'], 'video')

    def test_khong_ocr_thi_chi_clip(self):
        kq = quyet_dinh(xs(tai_lieu=0.6, video=0.3), None, CH)
        self.assertEqual(kq['nhan'], 'tai-lieu')


if __name__ == '__main__':
    unittest.main()
