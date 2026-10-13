"use client";

import { useCallback, useEffect, useMemo, useState } from "react";
import { useRouter } from "next/navigation";
import { api, qs } from "@/lib/api";
import { BuoiHoc, NguoiDung } from "@/lib/types";
import { Spinner, Select } from "@/components/ui";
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
  const { user, coQuyen } = useAuth();
  const [offset, setOffset] = useState(0);
  const [buois, setBuois] = useState<BuoiHoc[]>([]);
  const [gvs, setGvs] = useState<NguoiDung[]>([]);
  const [gvFilter, setGvFilter] = useState("");
  const [loading, setLoading] = useState(true);

  const roles = useMemo(() => (user?.vai_tros || []).map((v) => v.ma), [user]);
  // Admin / Quản lý xem tất cả lớp; giáo viên chỉ xem lớp mình phụ trách.
  const xemTatCa = roles.includes("admin") || roles.includes("quan_ly") || coQuyen("cau_hinh", "manage");
  const laGiaoVien = roles.includes("giao_vien");
  const gvCuaToi = !xemTatCa && laGiaoVien ? user?.id || "" : "";

  const batDau = useMemo(() => dauTuan(offset), [offset]);
  const ketThuc = useMemo(() => {
    const d = new Date(batDau);
    d.setDate(d.getDate() + 7);
    return d;
  }, [batDau]);

  useEffect(() => {
    if (xemTatCa) api.get<NguoiDung[]>("/auth/nhan-vien?vai_tro=giao_vien").then((r) => setGvs(r.data ?? []));
  }, [xemTatCa]);

  const tai = useCallback(() => {
    setLoading(true);
    const gv = xemTatCa ? gvFilter : gvCuaToi;
    api
      .get<BuoiHoc[]>("/buoi-hoc" + qs({ giao_vien_id: gv, tu: batDau.toISOString(), den: ketThuc.toISOString() }))
      .then((r) => setBuois(r.data ?? []))
      .finally(() => setLoading(false));
  }, [batDau, ketThuc, gvFilter, gvCuaToi, xemTatCa]);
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

  const nhanTuan = `${batDau.toLocaleDateString("vi-VN", { day: "2-digit", month: "2-digit" })} – ${new Date(
    ketThuc.getTime() - 86400000,
  ).toLocaleDateString("vi-VN", { day: "2-digit", month: "2-digit", year: "numeric" })}`;

  return (
    <div>
      <div className="mb-4 flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Lịch dạy</h1>
          <p className="text-sm text-slate-500">
            {xemTatCa ? "Toàn bộ lớp của trung tâm." : "Các lớp bạn phụ trách."}
          </p>
        </div>
        <div className="flex items-center gap-2">
          {xemTatCa && (
            <Select value={gvFilter} onChange={(e) => setGvFilter(e.target.value)} className="w-48">
              <option value="">Tất cả giáo viên</option>
              {gvs.map((g) => (
                <option key={g.id} value={g.id}>
                  {g.ho_ten}
                </option>
              ))}
            </Select>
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

      <div className="mb-3 text-sm font-medium text-slate-600">Tuần {nhanTuan}</div>

      {loading ? (
        <Spinner />
      ) : (
        <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white">
          <div className="min-w-[760px]">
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
                  {/* sự kiện */}
                  {theoNgay[i].map((b) => {
                    const start = new Date(b.ngay_gio);
                    const phutTuDau = (start.getHours() - GIO_BAT_DAU) * 60 + start.getMinutes();
                    const top = (phutTuDau / 60) * PX_GIO;
                    const height = Math.max(((b.thoi_luong || 90) / 60) * PX_GIO, 24);
                    const mau = mauLop(b.lop_hoc_id);
                    const huy = b.trang_thai === "huy";
                    return (
                      <button
                        key={b.id}
                        onClick={() => router.push(`/lop-hoc/${b.lop_hoc_id}`)}
                        title={`${b.lop_hoc?.ten || ""} · ${b.lop_hoc?.giao_vien?.ho_ten || ""}`}
                        className="absolute left-0.5 right-0.5 overflow-hidden rounded-md px-1.5 py-1 text-left text-white shadow-sm transition hover:brightness-95"
                        style={{
                          top,
                          height,
                          backgroundColor: mau,
                          opacity: huy ? 0.45 : 1,
                          textDecoration: huy ? "line-through" : "none",
                        }}
                      >
                        <div className="text-[11px] font-semibold leading-tight">
                          {start.toLocaleTimeString("vi-VN", { hour: "2-digit", minute: "2-digit" })}
                        </div>
                        <div className="truncate text-[11px] leading-tight">{b.lop_hoc?.ten || "Lớp"}</div>
                        {height > 44 && (
                          <div className="truncate text-[10px] leading-tight opacity-90">
                            {b.phong ? `P.${b.phong}` : ""} {b.lop_hoc?.giao_vien?.ho_ten ? `· ${b.lop_hoc.giao_vien.ho_ten}` : ""}
                          </div>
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
    </div>
  );
}
