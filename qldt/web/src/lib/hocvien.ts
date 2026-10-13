import { HocVien, PhuHuynh } from "./types";

// Lấy bố / mẹ từ danh sách phụ huynh của học viên theo quan hệ.
export function layBo(hv: HocVien): PhuHuynh | undefined {
  return hv.phu_huynhs?.find((p) => p.quan_he === "bo");
}

export function layMe(hv: HocVien): PhuHuynh | undefined {
  return hv.phu_huynhs?.find((p) => p.quan_he === "me");
}
