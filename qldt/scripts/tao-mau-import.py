#!/usr/bin/env python3
"""
Tạo các file Excel mẫu để import hàng loạt vào QLĐT (học viên, giáo viên, nhân sự công ty, lớp học).

Chạy:  python3 scripts/tao-mau-import.py
Kết quả: src/CodeDream.Ui/wwwroot/mau-import/*.xlsx (web tải về ở nút "Import Excel" của từng trang).

Tên cột phải khớp với phía API (src/CodeDream.Api/Services/NhapDuLieuService.cs): API so khớp theo phần chữ
trước dấu "(" của tiêu đề, không phân biệt hoa thường/dấu, bỏ dấu "*". Sửa cột ở đây thì sửa cả ở đó.
"""
import os
from openpyxl import Workbook
from openpyxl.styles import Alignment, Font, PatternFill, Border, Side
from openpyxl.worksheet.datavalidation import DataValidation
from openpyxl.utils import get_column_letter

THU_MUC = os.path.join(os.path.dirname(__file__), "..", "src", "CodeDream.Ui", "wwwroot", "mau-import")
SO_DONG = 2000  # số dòng áp định dạng chữ / danh sách chọn

# (tiêu đề, bắt buộc, kiểu, mô tả, ví dụ, danh sách chọn)
# kiểu: "chu" (văn bản), "ngay" (dd/mm/yyyy, để dạng chữ), "so"
MAU = {
    "hoc-vien": ("Học viên", [
        ("Họ tên *", True, "chu", "Họ và tên học viên.", "Nguyễn Văn An", None),
        ("Ngày sinh (dd/mm/yyyy)", False, "ngay", "Ngày/tháng/năm sinh.", "15/03/2014", None),
        ("Giới tính", False, "chu", "Nam hoặc Nữ.", "Nam", ["Nam", "Nữ"]),
        ("Trường", False, "chu", "Trường đang học.", "THCS Cầu Giấy", None),
        ("SĐT học viên", False, "chu", "Số điện thoại của học viên (nếu có).", "0912345678", None),
        ("Email", False, "chu", "Email học viên.", "an@gmail.com", None),
        ("Ngày vào (dd/mm/yyyy)", False, "ngay", "Ngày vào trung tâm. Trống = hôm nay.", "01/09/2026", None),
        ("Trạng thái", False, "chu", "Tiềm năng / Đang học / Bảo lưu / Nghỉ. Trống = Đang học.", "Đang học",
         ["Tiềm năng", "Đang học", "Bảo lưu", "Nghỉ"]),
        ("Họ tên bố", False, "chu", "Họ tên bố.", "Nguyễn Văn Bình", None),
        ("SĐT bố", False, "chu", "Số điện thoại bố.", "0987654321", None),
        ("Họ tên mẹ", False, "chu", "Họ tên mẹ.", "Trần Thị Cúc", None),
        ("SĐT mẹ", False, "chu", "Số điện thoại mẹ.", "0977123456", None),
        ("Ghi chú", False, "chu", "Ghi chú tự do.", "", None),
    ], "Mỗi học viên được tự cấp tài khoản web học code (tên đăng nhập + mật khẩu) sau khi nhập. "
       "Học viên trùng họ tên và ngày sinh với hồ sơ đã có sẽ được báo trùng và bỏ qua."),
    "giao-vien": ("Giáo viên", [
        ("Họ tên *", True, "chu", "Họ và tên giáo viên / trợ giảng.", "Đỗ Tuấn Sơn", None),
        ("SĐT * (dùng để đăng nhập)", True, "chu", "Số điện thoại, cũng là tài khoản đăng nhập QLĐT. Không được trùng.", "0912000111", None),
        ("Email", False, "chu", "Email.", "son@codedream.edu.vn", None),
        ("Mật khẩu (trống = tự tạo)", False, "chu", "Ít nhất 6 ký tự. Trống thì hệ thống tự tạo, xem ở cột Tài khoản trang Nhân sự.", "", None),
        ("Loại", False, "chu", "Giáo viên hoặc Trợ giảng. Trống = Giáo viên.", "Giáo viên", ["Giáo viên", "Trợ giảng"]),
        ("Mã NV", False, "chu", "Mã nhân viên.", "CDHN120", None),
        ("Phòng ban", False, "chu", "Phòng ban.", "Đào tạo", None),
        ("Chức vụ", False, "chu", "Chức vụ.", "CTV bậc 2", None),
        ("Ngày sinh (dd/mm/yyyy)", False, "ngay", "Ngày sinh.", "20/05/1999", None),
        ("Nơi công tác", False, "chu", "Nơi công tác.", "ĐH Bách Khoa", None),
        ("Bằng cấp", False, "chu", "Bằng cấp / chứng chỉ.", "Kỹ sư CNTT", None),
        ("Lớp mục tiêu", False, "chu", "Các lớp có thể dạy, cách nhau dấu phẩy.", "C1, C2, P1", None),
        ("Bậc lương (tên bậc)", False, "chu", "Tên bậc đúng như ở trang Bậc & lương.", "CTV bậc 2", None),
        ("Tổng giờ tích luỹ", False, "so", "Số giờ đã dạy tính đến nay.", "120", None),
    ], "Số điện thoại trùng tài khoản đã có sẽ bị báo lỗi."),
    "nhan-su": ("Nhân sự công ty", [
        ("Họ tên *", True, "chu", "Họ và tên.", "Lê Thị Hoa", None),
        ("SĐT * (dùng để đăng nhập)", True, "chu", "Số điện thoại, cũng là tài khoản đăng nhập QLĐT. Không được trùng.", "0901000009", None),
        ("Email", False, "chu", "Email.", "hoa@codedream.edu.vn", None),
        ("Mật khẩu (trống = tự tạo)", False, "chu", "Ít nhất 6 ký tự. Trống thì hệ thống tự tạo.", "", None),
        ("Vai trò * (nhiều vai trò cách nhau dấu phẩy)", True, "chu",
         "Quản lý / Lễ tân - Kế toán / Sale / Admin. Nhiều vai trò: cách nhau dấu phẩy.", "Quản lý",
         ["Quản lý", "Lễ tân - Kế toán", "Sale", "Admin"]),
        ("Mã NV", False, "chu", "Mã nhân viên.", "CDVP005", None),
        ("Phòng ban", False, "chu", "Phòng ban.", "Vận hành", None),
        ("Chức vụ", False, "chu", "Chức vụ.", "Quản lý lớp", None),
    ], "Số điện thoại trùng tài khoản đã có sẽ bị báo lỗi."),
    "lop-hoc": ("Lớp học", [
        ("Khoá học * (tên hoặc mã)", True, "chu", "Tên khoá (vd Python 1) hoặc mã khoá (vd P1), như ở trang Khoá học.", "Python 1", None),
        ("Tên lớp *", True, "chu", "Tên lớp.", "CDTDH-P1-0926-01 Python 1 Tối T3 T5", None),
        ("Mã lớp", False, "chu", "Mã lớp.", "CDTDH-P1-0926-01", None),
        ("Lớp học thử", False, "chu", "Có = lớp học thử (ở tab Lớp học thử). Trống = lớp chính thức.", "Không", ["Có", "Không"]),
        ("Số buổi học thử", False, "so", "Chỉ với lớp học thử, 1–20. Trống = 2.", "", None),
        ("Giáo viên (SĐT hoặc họ tên)", False, "chu", "SĐT hoặc họ tên giáo viên đã có trong hệ thống.", "0912000111", None),
        ("Trợ giảng (SĐT hoặc họ tên)", False, "chu", "SĐT hoặc họ tên trợ giảng.", "", None),
        ("Quản lý (trống = tự giao)", False, "chu", "SĐT hoặc họ tên quản lý. Trống = hệ thống tự giao quản lý đang ít lớp nhất.", "", None),
        ("Cơ sở (mã hoặc tên)", False, "chu", "Mã hoặc tên cơ sở như ở trang Cơ sở.", "CDTDH", None),
        ("Hình thức", False, "chu", "Offline hoặc Online. Trống = Offline.", "Offline", ["Offline", "Online"]),
        ("Phòng", False, "chu", "Phòng học (lớp offline).", "P201", None),
        ("Link học", False, "chu", "Link học (lớp online).", "", None),
        ("Sĩ số tối đa", False, "so", "Số học viên tối đa.", "12", None),
        ("Ngày bắt đầu * (dd/mm/yyyy)", True, "ngay", "Ngày bắt đầu, dùng để sinh lịch dạy.", "15/09/2026", None),
        ("Ngày kết thúc (dd/mm/yyyy)", False, "ngay", "Trống = sinh đủ số buổi của khoá.", "", None),
        ("Lịch học * (VD: T3 18:30-20:30; T5 18:30-20:30)", True, "chu",
         "Các buổi trong tuần, cách nhau dấu chấm phẩy. Thứ: T2..T7, CN.", "T3 18:30-20:30; T5 18:30-20:30", None),
        ("Link nhóm Zalo", False, "chu", "Link nhóm Zalo của lớp.", "", None),
        ("Ghi chú", False, "chu", "Ghi chú.", "", None),
    ], "Mỗi lớp nhập xong được tự sinh lịch dạy (các buổi học) theo Lịch học, Ngày bắt đầu và số buổi của khoá; "
       "buổi trùng giáo viên/phòng với lớp khác sẽ bị bỏ và báo lại."),
}

XANH = PatternFill("solid", fgColor="10B981")
XAM = PatternFill("solid", fgColor="F1F5F9")
VANG = PatternFill("solid", fgColor="FEF3C7")
VIEN = Border(*(Side(style="thin", color="CBD5E1"),) * 4)


def tao(ma, ten, cot, ghi_chu):
    wb = Workbook()
    ws = wb.active
    ws.title = ten
    for i, (tieu_de, bat_buoc, kieu, _mo_ta, _vd, chon) in enumerate(cot, start=1):
        c = ws.cell(row=1, column=i, value=tieu_de)
        c.font = Font(bold=True, color="FFFFFF")
        c.fill = XANH
        c.alignment = Alignment(vertical="center", wrap_text=True)
        c.border = VIEN
        chu = get_column_letter(i)
        ws.column_dimensions[chu].width = max(14, min(40, len(tieu_de) + 4))
        if kieu in ("chu", "ngay"):
            # Định dạng chữ: giữ số 0 đầu SĐT, ngày nhập dd/mm/yyyy không bị Excel đổi.
            for r in range(2, SO_DONG + 2):
                ws.cell(row=r, column=i).number_format = "@"
        if chon:
            dv = DataValidation(type="list", formula1='"' + ",".join(chon) + '"', allow_blank=True,
                                showErrorMessage=False)
            dv.add(f"{chu}2:{chu}{SO_DONG + 1}")
            ws.add_data_validation(dv)
    ws.row_dimensions[1].height = 36
    ws.freeze_panes = "A2"

    hd = wb.create_sheet("Hướng dẫn")
    hd["A1"] = f"Mẫu import {ten.lower()} — QLĐT Code Dream"
    hd["A1"].font = Font(bold=True, size=14)
    hd["A2"] = ("Nhập dữ liệu ở sheet \"" + ten + "\", mỗi dòng một " + ten.lower() + ". Giữ nguyên dòng tiêu đề. "
                "Cột có dấu * là bắt buộc. Lên trang tương ứng trong QLĐT, bấm \"Import Excel\", chọn file: "
                "hệ thống kiểm tra và báo lỗi từng dòng trước, bấm xác nhận mới nhập.")
    hd["A3"] = ghi_chu
    for r in ("A2", "A3"):
        hd[r].alignment = Alignment(wrap_text=True, vertical="top")
        hd.merge_cells(f"{r}:D{r[1:]}")
        hd.row_dimensions[int(r[1:])].height = 48
    hd.append([])
    hd.append(["Cột", "Bắt buộc", "Cách nhập", "Ví dụ"])
    for c in hd[5]:
        c.font = Font(bold=True, color="FFFFFF")
        c.fill = XANH
    for tieu_de, bat_buoc, _k, mo_ta, vd, chon in cot:
        hd.append([tieu_de, "Có" if bat_buoc else "", mo_ta + (f" Chọn: {', '.join(chon)}." if chon else ""), vd])
    for row in hd.iter_rows(min_row=6, max_row=hd.max_row):
        for c in row:
            c.alignment = Alignment(wrap_text=True, vertical="top")
            c.border = VIEN
        if row[1].value == "Có":
            row[0].fill = VANG
    hd.append([])
    hd.append(["Dòng ví dụ (không có trong sheet nhập):"])
    hd.append([t for t, *_ in cot])
    hd.append([vd for *_x, vd, _c in cot])
    for c in hd[hd.max_row - 1]:
        c.font = Font(bold=True)
        c.fill = XAM
    for chu, rong in zip("ABCD", (36, 10, 70, 30)):
        hd.column_dimensions[chu].width = rong

    os.makedirs(THU_MUC, exist_ok=True)
    duong = os.path.join(THU_MUC, f"{ma}.xlsx")
    wb.save(duong)
    print("Đã tạo", os.path.relpath(duong))


if __name__ == "__main__":
    for ma, (ten, cot, ghi_chu) in MAU.items():
        tao(ma, ten, cot, ghi_chu)
