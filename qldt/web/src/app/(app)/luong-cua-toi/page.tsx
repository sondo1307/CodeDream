"use client";

import { useCallback, useEffect, useState } from "react";
import { api, qs } from "@/lib/api";
import { Card, Button, Input, Spinner, EmptyState } from "@/components/ui";
import { Table, Th, Td, Tr } from "@/components/Table";
import { dinhDangTien, dinhDangNgay } from "@/lib/format";

interface ChiTiet {
  ngay: string;
  mo_ta: string;
}
interface Luong {
  ho_ten: string;
  vai_tro: string;
  don_vi: string;
  so_luong: number;
  don_gia: number;
  luong: number;
  chi_tiet: ChiTiet[];
}
interface XacNhan {
  trang_thai: string; // da_xac_nhan | phan_hoi
  noi_dung?: string;
  luong_tinh: number;
}

function thangNay(): string {
  const d = new Date();
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, "0")}`;
}

export default function LuongCuaToiPage() {
  const [thang, setThang] = useState(thangNay());
  const [luong, setLuong] = useState<Luong | null>(null);
  const [xn, setXn] = useState<XacNhan | null>(null);
  const [loading, setLoading] = useState(true);
  const [moPhanHoi, setMoPhanHoi] = useState(false);
  const [noiDung, setNoiDung] = useState("");
  const [thongBao, setThongBao] = useState("");
  const [guiDang, setGuiDang] = useState(false);

  const tai = useCallback(() => {
    setLoading(true);
    setThongBao("");
    api
      .get<{ luong: Luong | null; xac_nhan: XacNhan | null }>("/luong-cua-toi" + qs({ thang }))
      .then((r) => {
        setLuong(r.data?.luong ?? null);
        setXn(r.data?.xac_nhan ?? null);
      })
      .finally(() => setLoading(false));
  }, [thang]);
  useEffect(() => tai(), [tai]);

  async function xacNhan() {
    setGuiDang(true);
    try {
      await api.post("/luong-cua-toi/xac-nhan", { thang });
      setThongBao("Đã xác nhận lương tháng này.");
      tai();
    } finally {
      setGuiDang(false);
    }
  }

  async function guiPhanHoi() {
    if (!noiDung.trim()) return;
    setGuiDang(true);
    try {
      await api.post("/luong-cua-toi/phan-hoi", { thang, noi_dung: noiDung });
      setMoPhanHoi(false);
      setNoiDung("");
      setThongBao("Đã gửi phản hồi tới admin. Trung tâm sẽ kiểm tra lại.");
      tai();
    } finally {
      setGuiDang(false);
    }
  }

  return (
    <div className="mx-auto max-w-3xl">
      <div className="mb-4 flex flex-wrap items-center justify-between gap-2">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Lương của tôi</h1>
          <p className="text-sm text-slate-500">Xem lương tháng của bạn và xác nhận đúng/sai.</p>
        </div>
        <Input type="month" value={thang} onChange={(e) => setThang(e.target.value)} className="w-40" />
      </div>

      {loading ? (
        <Spinner />
      ) : !luong || luong.so_luong === 0 ? (
        <EmptyState>Tháng này bạn chưa có dữ liệu lương.</EmptyState>
      ) : (
        <>
          <div className="mb-4 grid grid-cols-1 gap-4 sm:grid-cols-3">
            <Card>
              <div className="text-sm text-slate-500">{luong.vai_tro === "sale" ? "Lead đã chốt" : "Buổi đã dạy"}</div>
              <div className="mt-1 text-2xl font-bold text-slate-800">{luong.so_luong}</div>
            </Card>
            <Card>
              <div className="text-sm text-slate-500">Đơn giá/{luong.don_vi}</div>
              <div className="mt-1 text-2xl font-bold text-slate-800">{dinhDangTien(luong.don_gia)}</div>
            </Card>
            <Card>
              <div className="text-sm text-slate-500">Lương thực nhận</div>
              <div className="mt-1 text-2xl font-bold text-brand">{dinhDangTien(luong.luong)}</div>
            </Card>
          </div>

          {/* Trạng thái xác nhận */}
          {xn?.trang_thai === "da_xac_nhan" && (
            <div className="mb-4 rounded-lg bg-green-50 px-4 py-3 text-sm text-green-700">
              ✓ Bạn đã xác nhận lương tháng này là đúng.
            </div>
          )}
          {xn?.trang_thai === "phan_hoi" && (
            <div className="mb-4 rounded-lg bg-amber-50 px-4 py-3 text-sm text-amber-700">
              Bạn đã gửi phản hồi: &quot;{xn.noi_dung}&quot;. Trung tâm đang kiểm tra.
            </div>
          )}
          {thongBao && <div className="mb-4 rounded-lg bg-blue-50 px-4 py-3 text-sm text-blue-700">{thongBao}</div>}

          {/* Nút xác nhận / báo sai */}
          {!moPhanHoi && (
            <div className="mb-5 flex gap-2">
              <Button onClick={xacNhan} disabled={guiDang}>✓ Xác nhận đúng</Button>
              <Button variant="secondary" onClick={() => setMoPhanHoi(true)} disabled={guiDang}>Báo sai / Phản hồi</Button>
            </div>
          )}
          {moPhanHoi && (
            <Card className="mb-5">
              <div className="mb-2 text-sm font-semibold text-slate-700">Nhập nội dung phản hồi gửi admin</div>
              <textarea
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
                rows={3}
                value={noiDung}
                onChange={(e) => setNoiDung(e.target.value)}
                placeholder="Ví dụ: Em thấy thiếu buổi dạy ngày .../ sai đơn giá..."
                autoFocus
              />
              <div className="mt-2 flex justify-end gap-2">
                <Button variant="secondary" onClick={() => { setMoPhanHoi(false); setNoiDung(""); }}>Hủy</Button>
                <Button onClick={guiPhanHoi} disabled={guiDang || !noiDung.trim()}>Gửi phản hồi</Button>
              </div>
            </Card>
          )}

          <h3 className="mb-2 font-semibold text-slate-700">Chi tiết</h3>
          <Table head={<tr><Th>Ngày</Th><Th>Nội dung</Th></tr>}>
            {luong.chi_tiet.map((c, i) => (
              <Tr key={i}>
                <Td className="w-32">{dinhDangNgay(c.ngay)}</Td>
                <Td>{c.mo_ta}</Td>
              </Tr>
            ))}
          </Table>
        </>
      )}
    </div>
  );
}
