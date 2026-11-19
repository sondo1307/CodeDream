"use client";

import { useCallback, useEffect, useState } from "react";
import { api, qs } from "@/lib/api";
import { Card, Input, Select, Spinner, EmptyState, Badge } from "@/components/ui";
import { Table, Th, Td } from "@/components/Table";
import { dinhDangTien, dinhDangNgay } from "@/lib/format";

interface ChiTiet {
  ngay: string;
  mo_ta: string;
}
interface NhanSuLuong {
  nguoi_dung_id: string;
  ho_ten: string;
  vai_tro: string; // giao_vien | sale
  don_vi: string; // "buổi" | "lead chốt"
  so_luong: number;
  don_gia: number;
  luong: number;
  chi_tiet: ChiTiet[];
}

function thangNay(): string {
  const d = new Date();
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, "0")}`;
}

export default function LuongNhanVien() {
  const [thang, setThang] = useState(thangNay());
  const [vaiTro, setVaiTro] = useState("");
  const [ds, setDs] = useState<NhanSuLuong[]>([]);
  const [loading, setLoading] = useState(true);
  const [moRong, setMoRong] = useState<string | null>(null);

  const tai = useCallback(() => {
    setLoading(true);
    api
      .get<{ ds: NhanSuLuong[] }>("/bao-cao/luong-nhan-vien" + qs({ thang, vai_tro: vaiTro }))
      .then((r) => setDs(r.data?.ds ?? []))
      .finally(() => setLoading(false));
  }, [thang, vaiTro]);
  useEffect(() => tai(), [tai]);

  const tongLuong = ds.reduce((s, n) => s + n.luong, 0);
  const tongGV = ds.filter((n) => n.vai_tro === "giao_vien").reduce((s, n) => s + n.luong, 0);
  const tongSale = ds.filter((n) => n.vai_tro === "sale").reduce((s, n) => s + n.luong, 0);

  return (
    <div>
      <h2 className="mb-1 text-lg font-bold text-slate-800">Lương nhân viên</h2>
      <p className="mb-3 text-sm text-slate-500">
        Lương tháng của giáo viên (theo buổi dạy) và sale (theo lead chốt). Đơn giá sửa ở tab <b>Giáo viên</b>.
      </p>

      <div className="mb-4 flex flex-wrap items-center gap-2">
        <Input type="month" value={thang} onChange={(e) => setThang(e.target.value)} className="w-40" />
        <Select value={vaiTro} onChange={(e) => setVaiTro(e.target.value)} className="w-44">
          <option value="">Tất cả nhân viên</option>
          <option value="giao_vien">Giáo viên</option>
          <option value="sale">Sale</option>
        </Select>
      </div>

      <div className="mb-4 grid grid-cols-1 gap-4 sm:grid-cols-3">
        <Card>
          <div className="text-sm text-slate-500">Tổng lương chi trả</div>
          <div className="mt-1 text-2xl font-bold text-brand">{dinhDangTien(tongLuong)}</div>
        </Card>
        <Card>
          <div className="text-sm text-slate-500">Lương giáo viên</div>
          <div className="mt-1 text-2xl font-bold text-slate-800">{dinhDangTien(tongGV)}</div>
        </Card>
        <Card>
          <div className="text-sm text-slate-500">Lương sale</div>
          <div className="mt-1 text-2xl font-bold text-slate-800">{dinhDangTien(tongSale)}</div>
        </Card>
      </div>

      {loading ? (
        <Spinner />
      ) : ds.length === 0 ? (
        <EmptyState>Không có dữ liệu lương trong tháng này.</EmptyState>
      ) : (
        <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white">
          <table className="w-full text-sm">
            <thead className="border-b border-slate-200 bg-slate-50 text-left text-xs uppercase tracking-wide text-slate-500">
              <tr>
                <Th>Nhân viên</Th>
                <Th>Vai trò</Th>
                <Th className="text-right">Khối lượng</Th>
                <Th className="text-right">Đơn giá</Th>
                <Th className="text-right">Lương</Th>
                <Th></Th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {ds.map((n) => (
                <NsRows key={n.nguoi_dung_id} n={n} moRong={moRong === n.nguoi_dung_id} onToggle={() => setMoRong(moRong === n.nguoi_dung_id ? null : n.nguoi_dung_id)} />
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}

function NsRows({ n, moRong, onToggle }: { n: NhanSuLuong; moRong: boolean; onToggle: () => void }) {
  return (
    <>
      <tr className="hover:bg-slate-50">
        <Td className="font-medium text-slate-800">{n.ho_ten}</Td>
        <Td>
          <Badge tt={n.vai_tro === "giao_vien" ? "active" : "moi"} />
          <span className="ml-1 text-xs text-slate-500">{n.vai_tro === "giao_vien" ? "Giáo viên" : "Sale"}</span>
        </Td>
        <Td className="text-right">{n.so_luong} {n.don_vi}</Td>
        <Td className="text-right text-slate-600">{dinhDangTien(n.don_gia)}</Td>
        <Td className="text-right font-semibold text-brand">{dinhDangTien(n.luong)}</Td>
        <Td className="text-right">
          {n.chi_tiet.length > 0 && (
            <button onClick={onToggle} className="rounded-lg border border-slate-300 px-2 py-1 text-xs text-slate-600 hover:bg-slate-50">
              {moRong ? "Ẩn" : "Chi tiết"}
            </button>
          )}
        </Td>
      </tr>
      {moRong && (
        <tr>
          <td colSpan={6} className="bg-slate-50 px-4 py-3">
            <div className="overflow-hidden rounded-lg border border-slate-200 bg-white">
              <table className="w-full text-sm">
                <thead className="bg-slate-50 text-left text-xs uppercase tracking-wide text-slate-500">
                  <tr>
                    <th className="px-3 py-2 font-semibold">Ngày</th>
                    <th className="px-3 py-2 font-semibold">Nội dung</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100">
                  {n.chi_tiet.map((c, i) => (
                    <tr key={i}>
                      <td className="w-32 px-3 py-2 text-slate-600">{dinhDangNgay(c.ngay)}</td>
                      <td className="px-3 py-2 text-slate-700">{c.mo_ta}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </td>
        </tr>
      )}
    </>
  );
}
