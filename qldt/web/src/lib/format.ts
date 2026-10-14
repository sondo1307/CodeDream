// Tiện ích định dạng tiếng Việt.

export function dinhDangTien(v: number | undefined | null): string {
  if (v == null) return "0₫";
  return new Intl.NumberFormat("vi-VN").format(v) + "₫";
}

export function dinhDangNgay(iso?: string | null): string {
  if (!iso) return "—";
  const d = new Date(iso);
  if (isNaN(d.getTime())) return "—";
  return d.toLocaleDateString("vi-VN");
}

export function dinhDangNgayGio(iso?: string | null): string {
  if (!iso) return "—";
  const d = new Date(iso);
  if (isNaN(d.getTime())) return "—";
  return d.toLocaleString("vi-VN", {
    hour: "2-digit",
    minute: "2-digit",
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
  });
}

const THU: Record<number, string> = {
  1: "Thứ 2",
  2: "Thứ 3",
  3: "Thứ 4",
  4: "Thứ 5",
  5: "Thứ 6",
  6: "Thứ 7",
  7: "Chủ nhật",
};
export function tenThu(thu: number): string {
  return THU[thu] || `Thứ ${thu}`;
}

// Nhãn trạng thái dễ đọc.
export const NHAN_TRANG_THAI: Record<string, string> = {
  // học viên
  dang_hoc: "Đang học",
  bao_luu: "Bảo lưu",
  nghi: "Nghỉ",
  tiem_nang: "Tiềm năng",
  hoan_thanh: "Hoàn thành",
  // lớp
  sap_mo: "Sắp mở",
  tam_dung: "Tạm dừng",
  // buổi
  theo_ke_hoach: "Theo kế hoạch",
  da_day: "Đã dạy",
  huy: "Hủy",
  day_bu: "Dạy bù",
  // điểm danh
  co_mat: "Có mặt",
  vang: "Vắng",
  tre: "Trễ",
  co_phep: "Có phép",
  // lead
  moi: "Mới",
  dang_tu_van: "Đang tư vấn",
  hoc_thu: "Học thử",
  chot: "Đã chốt",
  mat: "Mất",
  // tài khoản
  active: "Hoạt động",
  inactive: "Chưa kích hoạt",
  locked: "Đã khóa",
  // thanh toán
  tien_mat: "Tiền mặt",
  chuyen_khoan: "Chuyển khoản",
  online: "Online",
  da_thanh_toan: "Đã thanh toán",
  cho_xu_ly: "Chờ xử lý",
  hoan: "Hoàn phí",
};

export function nhan(tt?: string): string {
  if (!tt) return "—";
  return NHAN_TRANG_THAI[tt] || tt;
}
