"use client";

import { useCallback, useEffect, useMemo, useState } from "react";
import { useRouter } from "next/navigation";
import { api, qs } from "@/lib/api";
import { BuoiHoc, NguoiDung } from "@/lib/types";
import { Spinner, Select, Badge } from "@/components/ui";
import { useAuth } from "@/lib/auth";

const GIO_BAT_DAU = 7; // 07:00
const GIO_KET_THUC = 22; // 22:00
const PX_GIO = 56; // chiều cao 1 giờ (px)
const THU_NGAN = ["T2", "T3", "T4", "T5", "T6", "T7", "CN"];

const BANG_MAU = ["#2563eb", "#059669", "#d97706", "#7c3aed", "#db2777", "#0891b2", "#dc2626", "#4f46e5"];
function mauLop(id: string): string {
  let h = 0;
  for (let i = 0; i < id.length; i++) h = (h * 31 + id.charCodeAt(i)) >>> 0;
  return BANG_MAU[h % BANG_MAU.length];
}

// Vị trí hiển thị 1 buổi sau khi xếp chống chồng giờ.
interface ViTri {
  b: BuoiHoc;
  topPx: number;
  heightPx: number;
  col: number; // cột thứ mấy trong nhóm trùng giờ
  cols: number; // tổng số cột của nhóm
}

// xepChong chia các buổi trùng giờ thành cột cạnh nhau (như Google Calendar).
// Thuật toán: gom thành cụm các buổi chồng lấn nhau, trong mỗi cụm gán cột theo
// kiểu "phân hoạch khoảng" (greedy), bề rộng mỗi buổi = 1/số-cột của cụm.
function xepChong(buois: BuoiHoc[]): ViTri[] {
  const evs = buois
    .map((b) => {
      const d = new Date(b.ngay_gio);
      const batDau = d.getHours() * 60 + d.getMinutes();
      const ketThuc = batDau + (b.thoi_luong || 90);
      return { b, batDau, ketThuc, col: 0 };
    })
    .sort((a, z) => a.batDau - z.batDau || a.ketThuc - z.ketThuc);

  const out: ViTri[] = [];
  let cum: typeof evs = [];
  let colEnds: number[] = []; // thời điểm kết thúc của buổi cuối trong mỗi cột
  let cumEnd = -1;

  const flush = () => {
    const cols = colEnds.length;
    for (const e of cum) {
      const top = ((e.batDau - GIO_BAT_DAU * 60) / 60) * PX_GIO;
      const height = Math.max(((e.ketThuc - e.batDau) / 60) * PX_GIO, 22);
      out.push({ b: e.b, topPx: Math.max(top, 0), heightPx: height, col: e.col, cols });
    }
    cum = [];
    colEnds = [];
    cumEnd = -1;
  };

  for (const e of evs) {
    if (cum.length > 0 && e.batDau >= cumEnd) flush(); // không còn chồng cụm cũ
    let datCot = false;
    for (let c = 0; c < colEnds.length; c++) {
      if (colEnds[c] <= e.batDau) {
        e.col = c;
        colEnds[c] = e.ketThuc;
        datCot = true;
        break;
      }
    }
    if (!datCot) {
      e.col = colEnds.length;
      colEnds.push(e.ketThuc);
    }
    cumEnd = Math.max(cumEnd, e.ketThuc);
    cum.push(e);
  }
  flush();
  return out;
}

// Thứ Hai đầu tuần của tuần chứa `base` + offset tuần.
function dauTuan(offset: number): Date {
  const d = new Date();
  const dow = (d.getDay() + 6) % 7; // T2 = 0
  d.setDate(d.getDate() - dow + offset * 7);
  d.setHours(0, 0, 0, 0);
  return d;
}

export default function LichPage() {
  const router = useRouter();
  const { user } = useAuth();
  const [offset, setOffset] = useState(0);
  const [buois, setBuois] = useState<BuoiHoc[]>([]);
  const [gvs, setGvs] = useState<NguoiDung[]>([]);
  const [gvFilter, setGvFilter] = useState("");
  const [qls, setQls] = useState<NguoiDung[]>([]);
  const [qlFilter, setQlFilter] = useState("");
  const [loading, setLoading] = useState(true);
  const [hover, setHover] = useState<{ b: BuoiHoc; x: number; y: number } | null>(null);

  const roles = useMemo(() => (user?.vai_tros || []).map((v) => v.ma), [user]);
  // Backend tự scope dữ liệu theo vai trò. Chỉ các vai trò "xem tất cả"
  // (admin, lễ tân/kế toán, sale) mới cần bộ lọc; quản lý/GV thấy sẵn lớp của họ.
  const xemTatCa = roles.includes("admin") || roles.includes("le_tan_ke_toan") || roles.includes("sale");
  const laQuanLy = !xemTatCa && roles.includes("quan_ly");

  const batDau = useMemo(() => dauTuan(offset), [offset]);
  const ketThuc = useMemo(() => {
    const d = new Date(batDau);
    d.setDate(d.getDate() + 7);
    return d;
  }, [batDau]);

  useEffect(() => {
    if (xemTatCa) {
      api.get<NguoiDung[]>("/auth/nhan-vien?vai_tro=giao_vien").then((r) => setGvs(r.data ?? []));
      api.get<NguoiDung[]>("/auth/nhan-vien?vai_tro=quan_ly").then((r) => setQls(r.data ?? []));
    }
  }, [xemTatCa]);

  const tai = useCallback(() => {
    setLoading(true);
    const gv = xemTatCa ? gvFilter : "";
    const ql = xemTatCa ? qlFilter : "";
    api
      .get<BuoiHoc[]>(
        "/buoi-hoc" + qs({ giao_vien_id: gv, quan_ly_id: ql, tu: batDau.toISOString(), den: ketThuc.toISOString() }),
      )
      .then((r) => setBuois(r.data ?? []))
      .finally(() => setLoading(false));
  }, [batDau, ketThuc, gvFilter, qlFilter, xemTatCa]);
  useEffect(() => tai(), [tai]);

  // Nhóm buổi theo ngày trong tuần (0=T2..6=CN).
  const theoNgay: BuoiHoc[][] = useMemo(() => {
    const arr: BuoiHoc[][] = [[], [], [], [], [], [], []];
    for (const b of buois) {
      const d = new Date(b.ngay_gio);
      const idx = (d.getDay() + 6) % 7;
      arr[idx].push(b);
    }
    return arr;
  }, [buois]);

  const ngayCot = Array.from({ length: 7 }, (_, i) => {
    const d = new Date(batDau);
    d.setDate(d.getDate() + i);
    return d;
  });
  const homNay = new Date();
  const laHomNay = (d: Date) => d.toDateString() === homNay.toDateString();

  const gioLabels = Array.from({ length: GIO_KET_THUC - GIO_BAT_DAU }, (_, i) => GIO_BAT_DAU + i);

  const dm = (d: Date) => `${String(d.getDate()).padStart(2, "0")}/${String(d.getMonth() + 1).padStart(2, "0")}`;
  const cuoiTuanD = new Date(ketThuc.getTime() - 86400000);
  const nhanTuan = `${dm(batDau)} – ${dm(cuoiTuanD)}/${cuoiTuanD.getFullYear()}`;

  return (
    <div>
      <div className="mb-4 flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Lịch dạy</h1>
          <p className="text-sm text-slate-500">
            {xemTatCa ? "Toàn bộ lớp của trung tâm." : laQuanLy ? "Các lớp bạn quản lý." : "Các lớp bạn phụ trách."}
          </p>
        </div>
        <div className="flex flex-wrap items-center gap-2">
          {xemTatCa && (
            <>
              <Select value={qlFilter} onChange={(e) => setQlFilter(e.target.value)} className="w-44" title="Lọc theo quản lý lớp">
                <option value="">Tất cả quản lý</option>
                {qls.map((q) => (
                  <option key={q.id} value={q.id}>
                    QL: {q.ho_ten}
                  </option>
                ))}
              </Select>
              <Select value={gvFilter} onChange={(e) => setGvFilter(e.target.value)} className="w-44" title="Lọc theo giáo viên">
                <option value="">Tất cả giáo viên</option>
                {gvs.map((g) => (
                  <option key={g.id} value={g.id}>
                    GV: {g.ho_ten}
                  </option>
                ))}
              </Select>
            </>
          )}
          <div className="flex items-center gap-1 rounded-lg border border-slate-300 bg-white">
            <button onClick={() => setOffset(offset - 1)} className="px-3 py-2 text-slate-600 hover:bg-slate-50">‹</button>
            <button onClick={() => setOffset(0)} className="border-x border-slate-200 px-3 py-2 text-sm font-medium text-slate-700 hover:bg-slate-50">
              Hôm nay
            </button>
            <button onClick={() => setOffset(offset + 1)} className="px-3 py-2 text-slate-600 hover:bg-slate-50">›</button>
          </div>
        </div>
      </div>

      <div className="mb-2 flex flex-wrap items-center justify-between gap-2">
        <span className="text-sm font-medium text-slate-600">Tuần {nhanTuan}</span>
        <span className="text-xs text-slate-400">Lớp trùng giờ được xếp cạnh nhau · di chuột để xem đầy đủ</span>
      </div>

      {loading ? (
        <Spinner />
      ) : (
        <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white">
          <div className="min-w-[960px]">
            {/* Header các ngày */}
            <div className="grid border-b border-slate-200" style={{ gridTemplateColumns: "56px repeat(7, 1fr)" }}>
              <div />
              {ngayCot.map((d, i) => (
                <div key={i} className={`border-l border-slate-100 py-2 text-center ${laHomNay(d) ? "bg-blue-50" : ""}`}>
                  <div className="text-xs font-semibold text-slate-500">{THU_NGAN[i]}</div>
                  <div className={`text-sm font-bold ${laHomNay(d) ? "text-brand" : "text-slate-700"}`}>
                    {d.getDate()}/{d.getMonth() + 1}
                  </div>
                </div>
              ))}
            </div>

            {/* Lưới giờ + sự kiện */}
            <div className="grid" style={{ gridTemplateColumns: "56px repeat(7, 1fr)" }}>
              {/* Cột nhãn giờ */}
              <div className="relative" style={{ height: gioLabels.length * PX_GIO }}>
                {gioLabels.map((g) => (
                  <div key={g} className="absolute -translate-y-1/2 pr-2 text-right text-xs text-slate-400" style={{ top: (g - GIO_BAT_DAU) * PX_GIO, width: 56 }}>
                    {String(g).padStart(2, "0")}:00
                  </div>
                ))}
              </div>

              {/* 7 cột ngày */}
              {ngayCot.map((d, i) => (
                <div key={i} className={`relative border-l border-slate-100 ${laHomNay(d) ? "bg-blue-50/40" : ""}`} style={{ height: gioLabels.length * PX_GIO }}>
                  {/* đường kẻ giờ */}
                  {gioLabels.map((g) => (
                    <div key={g} className="absolute w-full border-t border-slate-100" style={{ top: (g - GIO_BAT_DAU) * PX_GIO }} />
                  ))}
                  {/* sự kiện — xếp cột cạnh nhau khi trùng giờ */}
                  {xepChong(theoNgay[i]).map(({ b, topPx, heightPx, col, cols }) => {
                    const start = new Date(b.ngay_gio);
                    const mau = mauLop(b.lop_hoc_id);
                    const huy = b.trang_thai === "huy";
                    const hep = cols >= 3; // cột rất hẹp khi ≥3 lớp trùng giờ
                    const gap = 2;
                    return (
                      <button
                        key={b.id}
                        onClick={() => router.push(`/lop-hoc/${b.lop_hoc_id}`)}
                        onMouseEnter={(e) => setHover({ b, x: e.clientX, y: e.clientY })}
                        onMouseMove={(e) => setHover({ b, x: e.clientX, y: e.clientY })}
                        onMouseLeave={() => setHover(null)}
                        className="absolute overflow-hidden rounded-md border border-white/70 px-1 py-0.5 text-left text-white shadow-sm transition hover:z-10 hover:brightness-95 hover:ring-2 hover:ring-slate-400"
                        style={{
                          top: topPx,
                          height: heightPx,
                          left: `calc(${(col / cols) * 100}% + ${gap}px)`,
                          width: `calc(${100 / cols}% - ${gap * 2}px)`,
                          backgroundColor: mau,
                          opacity: huy ? 0.45 : 1,
                          textDecoration: huy ? "line-through" : "none",
                        }}
                      >
                        <div className="flex items-center gap-1 text-[10px] font-semibold leading-tight">
                          <span>{start.toLocaleTimeString("vi-VN", { hour: "2-digit", minute: "2-digit" })}</span>
                          {b.phong && (
                            <span className="rounded bg-white/25 px-1 leading-none">{b.phong}</span>
                          )}
                        </div>
                        <div className="truncate text-[10px] leading-tight">{b.lop_hoc?.ten || "Lớp"}</div>
                        {!hep && heightPx > 46 && b.lop_hoc?.giao_vien?.ho_ten && (
                          <div className="truncate text-[9px] leading-tight opacity-90">{b.lop_hoc.giao_vien.ho_ten}</div>
                        )}
                      </button>
                    );
                  })}
                </div>
              ))}
            </div>
          </div>
        </div>
      )}

      {!loading && buois.length === 0 && (
        <p className="mt-4 text-center text-sm text-slate-400">Không có buổi học trong tuần này.</p>
      )}

      {hover && <TheTomTat hover={hover} />}
    </div>
  );
}

// Thẻ tóm tắt lớp hiện khi rê chuột vào một buổi học.
function TheTomTat({ hover }: { hover: { b: BuoiHoc; x: number; y: number } }) {
  const b = hover.b;
  const start = new Date(b.ngay_gio);
  const end = new Date(start.getTime() + (b.thoi_luong || 90) * 60000);
  const hhmm = (d: Date) => d.toLocaleTimeString("vi-VN", { hour: "2-digit", minute: "2-digit" });
  const W = 264;
  const vw = typeof window !== "undefined" ? window.innerWidth : 1200;
  const vh = typeof window !== "undefined" ? window.innerHeight : 800;
  const left = Math.min(hover.x + 14, vw - W - 8);
  const top = Math.min(hover.y + 14, vh - 180);

  return (
    <div
      className="pointer-events-none fixed z-50 rounded-xl border border-slate-200 bg-white p-3.5 shadow-xl"
      style={{ left, top, width: W }}
    >
      <div className="flex items-start gap-2">
        <span className="mt-1 h-3 w-3 shrink-0 rounded-full" style={{ backgroundColor: mauLop(b.lop_hoc_id) }} />
        <div className="min-w-0">
          <div className="font-semibold text-slate-800">{b.lop_hoc?.ten || "Lớp học"}</div>
          {b.lop_hoc?.khoa_hoc && (
            <div className="text-xs text-slate-500">
              {b.lop_hoc.khoa_hoc.ten}
              {b.lop_hoc.khoa_hoc.cap_do ? ` · ${b.lop_hoc.khoa_hoc.cap_do}` : ""}
            </div>
          )}
        </div>
      </div>

      <div className="mt-2.5 space-y-1.5 text-xs text-slate-600">
        <div className="flex items-center gap-2">
          <span className="w-4 text-center">🕐</span>
          <span>
            {hhmm(start)} – {hhmm(end)} · {start.toLocaleDateString("vi-VN", { weekday: "short", day: "2-digit", month: "2-digit" })}
          </span>
        </div>
        <div className="flex items-center gap-2">
          <span className="w-4 text-center">🏫</span>
          <span>Phòng {b.phong || "—"}</span>
        </div>
        <div className="flex items-center gap-2">
          <span className="w-4 text-center">👩‍🏫</span>
          {b.giao_vien_thay ? (
            <span className="text-orange-600">{b.giao_vien_thay.ho_ten} (dạy thay)</span>
          ) : (
            <span>{b.lop_hoc?.giao_vien?.ho_ten || "Chưa gán giáo viên"}</span>
          )}
        </div>
        {b.lop_hoc?.quan_ly?.ho_ten && (
          <div className="flex items-center gap-2">
            <span className="w-4 text-center">📋</span>
            <span>QL: {b.lop_hoc.quan_ly.ho_ten}</span>
          </div>
        )}
      </div>

      <div className="mt-2.5 flex items-center justify-between">
        <Badge tt={b.trang_thai} />
        <span className="text-[11px] text-slate-400">Nhấp để mở lớp</span>
      </div>
    </div>
  );
}
