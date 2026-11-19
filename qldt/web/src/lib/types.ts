// Kiểu dữ liệu khớp với model backend (Go).

export interface VaiTro {
  id: string;
  ma: string;
  ten: string;
  quyen: string[];
}

export interface NguoiDung {
  id: string;
  ho_ten: string;
  so_dien_thoai: string;
  email: string;
  trang_thai: string;
  vai_tros?: VaiTro[];
}

export interface HocVien {
  id: string;
  ho_ten: string;
  ngay_sinh?: string | null;
  gioi_tinh?: string;
  truong?: string;
  so_dien_thoai?: string;
  email?: string;
  tai_khoan_oj?: string;
  ghi_chu?: string;
  trang_thai: string;
  phu_huynhs?: PhuHuynh[];
  ghi_danhs?: GhiDanh[];
  created_at?: string;
}

export interface PhuHuynh {
  id: string;
  ho_ten: string;
  so_dien_thoai: string;
  email?: string;
  quan_he?: string;
  hoc_viens?: HocVien[];
}

export interface KhoaHoc {
  id: string;
  ten: string;
  mon?: string;
  cap_do?: string;
  so_buoi: number;
  hoc_phi: number;
  mo_ta?: string;
  kich_hoat: boolean;
}

export interface KhungLich {
  thu: number;
  gio_bat_dau: string;
  gio_ket_thuc: string;
}

export interface LopHoc {
  id: string;
  ten: string;
  khoa_hoc_id: string;
  khoa_hoc?: KhoaHoc;
  giao_vien_id?: string | null;
  giao_vien?: NguoiDung | null;
  quan_ly_id?: string | null;
  quan_ly?: NguoiDung | null;
  hinh_thuc?: string; // offline | online
  phong?: string;
  link_hoc?: string;
  si_so_toi_da: number;
  ngay_bat_dau?: string | null;
  ngay_ket_thuc?: string | null;
  trang_thai: string;
  lich?: KhungLich[];
}

export interface BuoiHoc {
  id: string;
  lop_hoc_id: string;
  lop_hoc?: LopHoc;
  ngay_gio: string;
  thoi_luong: number;
  noi_dung?: string;
  phong?: string;
  trang_thai: string;
  giao_vien_thay_id?: string | null;
  giao_vien_thay?: NguoiDung | null;
  diem_danhs?: DiemDanh[];
}

export interface GhiDanh {
  id: string;
  hoc_vien_id: string;
  hoc_vien?: HocVien;
  lop_hoc_id: string;
  lop_hoc?: LopHoc;
  ngay_ghi_danh: string;
  trang_thai: string;
}

export interface DiemDanh {
  id: string;
  buoi_hoc_id: string;
  hoc_vien_id: string;
  hoc_vien?: HocVien;
  trang_thai: string;
  ghi_chu?: string;
}

export interface CongNo {
  ghi_danh_id: string;
  hoc_vien_id: string;
  hoc_vien: string;
  lop_hoc: string;
  hoc_phi: number;
  da_thanh_toan: number;
  da_hoan: number;
  con_no: number;
}

export interface Lead {
  id: string;
  ten: string;
  so_dien_thoai: string;
  email?: string;
  nguon: string;
  trang_thai: string;
  quan_tam?: string;
  ghi_chu?: string;
  sale_id?: string | null;
  lich_goi_ke?: string | null;
}

export interface ThongBao {
  id: string;
  loai: string;
  tieu_de: string;
  noi_dung: string;
  trang_thai: string;
  created_at: string;
}

export interface TongQuan {
  hoc_vien_dang_hoc: number;
  tong_hoc_vien: number;
  lop_dang_hoc: number;
  doanh_thu_thang: number;
  tong_cong_no: number;
  lead_moi_thang: number;
  ty_le_chuyen_doi: number;
  buoi_hom_nay: number;
}

export interface PhanTrang {
  tong: number;
  trang: number;
  kich_thuoc: number;
}
