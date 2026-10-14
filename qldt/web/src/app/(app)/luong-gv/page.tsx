"use client";

import { useCallback, useEffect, useState } from "react";
import { api, qs } from "@/lib/api";
import { NguoiDung } from "@/lib/types";
import { Card, Button, Select, Input, Spinner, EmptyState, Badge } from "@/components/ui";
import { Table, Th, Td } from "@/components/Table";
import { dinhDangTien, dinhDangNgayGio } from "@/lib/format";

interface BuoiDay {
  buoi_id: string;
  ngay_gio: string;
  lop_ten: string;
  khoa_ten: string;
  mon: string;
  cap_do: string;
  phong: string;
  thoi_luong: number;
  trang_thai: string;
  la_day_thay: boolean;
}
interface LuongGV {
  giao_vien_id: string;
  giao_vien_ten: string;
  luong_moi_buoi: number;
  so_buoi_day: number;
  so_buoi_day_thay: number;
  tong_phut: number;
  luong_thuc_nhan: number;
  chi_tiet: BuoiDay[];
}

function thangNay(): string {
  const d = new Date();
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, "0")}`;
}

export default function LuongGVPage() {
  const [thang, setThang] = useState(thangNay());
  const [gvId, setGvId] = useState("");
  const [gvs, setGvs] = useState<NguoiDung[]>([]);
  const [ds, setDs] = useState<LuongGV[]>([]);
  const [loading, setLoading] = useState(true);
  const [moRong, setMoRong] = useState<string | null>(null);
  const [suaGia, setSuaGia] = useState<{ id: string; gia: string } | null>(null);

  useEffect(() => {
    api.get<NguoiDung[]>("/auth/nhan-vien?vai_tro=giao_vien").then((r) => setGvs(r.data ?? []));
  }, []);

  const tai = useCallback(() => {
    setLoading(true);
    api
      .get<{ ds: LuongGV[] }>("/bao-cao/luong-gv" + qs({ thang, giao_vien_id: gvId }))
      .then((r) => setDs(r.data?.ds ?? []))
      .finally(() => setLoading(false));
  }, [thang, gvId]);
  useEffect(() => tai(), [tai]);

  async function luuGia(id: string, gia: number) {
    await api.put(`/bao-cao/luong-gv/${id}/don-gia`, { luong_moi_buoi: gia });
    setSuaGia(null);
    tai();
  }

  const tongLuong = ds.reduce((s, g) => s + g.luong_thuc_nhan, 0);
  const tongBuoi = ds.reduce((s, g) => s + g.so_buoi_day, 0);

  return (
    <div>
      <div className="mb-1 flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Lương giáo viên</h1>
          <p className="text-sm text-slate-500">Tổng kết buổi đã dạy trong tháng (tính cả dạy thay) & lương thực nhận.</p>
        </div>
        <div className="flex items-center gap-2">
          <Input type="month" value={thang} onChange={(e) => setThang(e.target.value)} className="w-40" />
          <Select value={gvId} onChange={(e) => setGvId(e.target.value)} className="w-52">
            <option value="">Tất cả giáo viên</option>
            {gvs.map((g) => (
              <option key={g.id} value={g.id}>{g.ho_ten}</option>
            ))}
          </Select>
        </div>
      </div>

      <div className="mb-4 mt-3 grid grid-cols-1 gap-4 sm:grid-cols-3">
        <Card>
          <div className="text-sm text-slate-500">Tổng lương chi trả</div>
          <div className="mt-1 text-2xl font-bold text-brand">{dinhDangTien(tongLuong)}</div>
        </Card>
        <Card>
          <div className="text-sm text-slate-500">Tổng buổi đã dạy</div>
          <div className="mt-1 text-2xl font-bold text-slate-800">{tongBuoi}</div>
        </Card>
        <Card>
          <div className="text-sm text-slate-500">Số giáo viên</div>
          <div className="mt-1 text-2xl font-bold text-slate-800">{ds.length}</div>
        </Card>
      </div>

      {loading ? (
        <Spinner />
      ) : ds.length === 0 ? (
        <EmptyState>Không có buổi dạy nào trong tháng này.</EmptyState>
      ) : (
        <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white">
          <table className="w-full text-sm">
            <thead className="border-b border-slate-200 bg-slate-50 text-left text-xs uppercase tracking-wide text-slate-500">
              <tr>
                <Th>Giáo viên</Th>
                <Th className="text-right">Số buổi dạy</Th>
                <Th className="text-right">Trong đó dạy thay</Th>
                <Th className="text-right">Đơn giá/buổi</Th>
                <Th className="text-right">Lương thực nhận</Th>
                <Th></Th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {ds.map((g) => (
                <GvRows
                  key={g.giao_vien_id}
                  g={g}
                  moRong={moRong === g.giao_vien_id}
                  onToggle={() => setMoRong(moRong === g.giao_vien_id ? null : g.giao_vien_id)}
                  suaGia={suaGia?.id === g.giao_vien_id ? suaGia.gia : null}
                  onSua={() => setSuaGia({ id: g.giao_vien_id, gia: String(g.luong_moi_buoi) })}
                  onDoiGia={(v) => setSuaGia({ id: g.giao_vien_id, gia: v })}
                  onLuu={() => luuGia(g.giao_vien_id, Number(suaGia?.gia || 0))}
                  onHuy={() => setSuaGia(null)}
                />
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}

function GvRows({
  g,
  moRong,
  onToggle,
  suaGia,
  onSua,
  onDoiGia,
  onLuu,
  onHuy,
}: {
  g: LuongGV;
  moRong: boolean;
  onToggle: () => void;
  suaGia: string | null;
  onSua: () => void;
  onDoiGia: (v: string) => void;
  onLuu: () => void;
  onHuy: () => void;
}) {
  return (
    <>
      <tr className="hover:bg-slate-50">
        <Td className="font-medium text-slate-800">{g.giao_vien_ten}</Td>
        <Td className="text-right">{g.so_buoi_day}</Td>
        <Td className="text-right">{g.so_buoi_day_thay > 0 ? <span className="text-orange-600">{g.so_buoi_day_thay}</span> : "—"}</Td>
        <Td className="text-right">
          {suaGia !== null ? (
            <div className="flex items-center justify-end gap-1">
              <input
                type="number"
                value={suaGia}
                onChange={(e) => onDoiGia(e.target.value)}
                className="w-28 rounded border border-slate-300 px-2 py-1 text-right text-sm"
              />
              <button onClick={onLuu} className="rounded bg-brand px-2 py-1 text-xs text-white">Lưu</button>
              <button onClick={onHuy} className="rounded border border-slate-300 px-2 py-1 text-xs">Hủy</button>
            </div>
          ) : (
            <button onClick={onSua} className="text-slate-700 hover:text-brand hover:underline">
              {dinhDangTien(g.luong_moi_buoi)} ✎
            </button>
          )}
        </Td>
        <Td className="text-right font-semibold text-brand">{dinhDangTien(g.luong_thuc_nhan)}</Td>
        <Td className="text-right">
          <button onClick={onToggle} className="rounded-lg border border-slate-300 px-2 py-1 text-xs text-slate-600 hover:bg-slate-50">
            {moRong ? "Ẩn" : "Chi tiết"}
          </button>
        </Td>
      </tr>
      {moRong && (
        <tr>
          <td colSpan={6} className="bg-slate-50 px-4 py-3">
            <Table head={<tr><Th>Thời gian</Th><Th>Lớp</Th><Th>Môn / Cấp độ</Th><Th>Phòng</Th><Th>Vai trò</Th><Th>Trạng thái</Th></tr>}>
              {g.chi_tiet.map((b) => (
                <tr key={b.buoi_id} className="border-t border-slate-100">
                  <Td>{dinhDangNgayGio(b.ngay_gio)}</Td>
                  <Td className="font-medium text-slate-800">{b.lop_ten}</Td>
                  <Td>{b.mon || b.khoa_ten}{b.cap_do ? ` · ${b.cap_do}` : ""}</Td>
                  <Td>{b.phong || "—"}</Td>
                  <Td>{b.la_day_thay ? <span className="text-orange-600">Dạy thay</span> : "GV chính"}</Td>
                  <Td><Badge tt={b.trang_thai} /></Td>
                </tr>
              ))}
            </Table>
          </td>
        </tr>
      )}
    </>
  );
}
