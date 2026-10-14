"use client";

import { useCallback, useEffect, useState } from "react";
import { api } from "@/lib/api";
import { CongNo } from "@/lib/types";
import { Button, Input, Select, Spinner, EmptyState, Card } from "@/components/ui";
import { Table, Th, Td, Tr } from "@/components/Table";
import { Modal } from "@/components/Modal";
import { dinhDangTien } from "@/lib/format";

export default function BangCongNo() {
  const [ds, setDs] = useState<CongNo[]>([]);
  const [chiConNo, setChiConNo] = useState(true);
  const [loading, setLoading] = useState(true);
  const [thu, setThu] = useState<CongNo | null>(null);
  const [tb, setTb] = useState("");

  const tai = useCallback(() => {
    setLoading(true);
    api.get<CongNo[]>(`/cong-no?chi_con_no=${chiConNo}`).then((r) => setDs(r.data ?? [])).finally(() => setLoading(false));
  }, [chiConNo]);
  useEffect(() => tai(), [tai]);

  async function nhacPhi() {
    setTb("");
    try {
      const r = await api.post<{ so_ph_nhan: number }>("/cong-no/nhac-phi");
      setTb(`Đã gửi nhắc phí tới ${r.data?.so_ph_nhan ?? 0} phụ huynh.`);
    } catch (e) {
      setTb(e instanceof Error ? e.message : "Lỗi");
    }
  }

  const tongNo = ds.reduce((s, c) => s + (c.con_no > 0 ? c.con_no : 0), 0);

  return (
    <div>
      <div className="mb-5 flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Học phí & công nợ</h1>
          <p className="text-sm text-slate-500">Theo dõi công nợ và thu học phí.</p>
        </div>
        <Button variant="secondary" onClick={nhacPhi}>🔔 Nhắc phí tự động</Button>
      </div>

      {tb && <p className="mb-4 rounded-lg bg-blue-50 px-3 py-2 text-sm text-blue-700">{tb}</p>}

      <div className="mb-4 grid grid-cols-1 gap-4 sm:grid-cols-3">
        <Card>
          <div className="text-sm text-slate-500">Tổng công nợ hiển thị</div>
          <div className="mt-1 text-2xl font-bold text-red-600">{dinhDangTien(tongNo)}</div>
        </Card>
      </div>

      <div className="mb-4">
        <Select value={chiConNo ? "1" : "0"} onChange={(e) => setChiConNo(e.target.value === "1")} className="w-48">
          <option value="1">Chỉ còn nợ</option>
          <option value="0">Tất cả ghi danh</option>
        </Select>
      </div>

      {loading ? (
        <Spinner />
      ) : ds.length === 0 ? (
        <EmptyState>Không có công nợ.</EmptyState>
      ) : (
        <Table head={<tr><Th>Học viên</Th><Th>Lớp</Th><Th className="text-right">Học phí</Th><Th className="text-right">Đã thu</Th><Th className="text-right">Còn nợ</Th><Th></Th></tr>}>
          {ds.map((c) => (
            <Tr key={c.ghi_danh_id}>
              <Td className="font-medium text-slate-800">{c.hoc_vien}</Td>
              <Td>{c.lop_hoc}</Td>
              <Td className="text-right">{dinhDangTien(c.hoc_phi)}</Td>
              <Td className="text-right text-green-600">{dinhDangTien(c.da_thanh_toan - c.da_hoan)}</Td>
              <Td className={`text-right font-semibold ${c.con_no > 0 ? "text-red-600" : "text-slate-400"}`}>{dinhDangTien(c.con_no)}</Td>
              <Td className="text-right">
                {c.con_no > 0 && <Button variant="secondary" onClick={() => setThu(c)}>Thu phí</Button>}
              </Td>
            </Tr>
          ))}
        </Table>
      )}

      {thu && <ThuPhiModal congNo={thu} onClose={() => setThu(null)} onDone={tai} />}
    </div>
  );
}

function ThuPhiModal({ congNo, onClose, onDone }: { congNo: CongNo; onClose: () => void; onDone: () => void }) {
  const [soTien, setSoTien] = useState(congNo.con_no);
  const [phuongThuc, setPhuongThuc] = useState("tien_mat");
  const [loi, setLoi] = useState("");
  const [luu, setLuu] = useState(false);

  async function submit() {
    setLoi("");
    setLuu(true);
    try {
      await api.post("/thanh-toan", { ghi_danh_id: congNo.ghi_danh_id, so_tien: Number(soTien), phuong_thuc: phuongThuc });
      onClose();
      onDone();
    } catch (e) {
      setLoi(e instanceof Error ? e.message : "Lỗi");
    } finally {
      setLuu(false);
    }
  }

  return (
    <Modal open onClose={onClose} title={`Thu học phí — ${congNo.hoc_vien}`} footer={<><Button variant="secondary" onClick={onClose}>Hủy</Button><Button onClick={submit} disabled={luu}>{luu ? "Đang lưu..." : "Ghi nhận"}</Button></>}>
      <div className="space-y-3">
        <p className="text-sm text-slate-500">Lớp: {congNo.lop_hoc} · Còn nợ <span className="font-semibold text-red-600">{dinhDangTien(congNo.con_no)}</span></p>
        <Input label="Số tiền thu (₫)" type="number" value={soTien} onChange={(e) => setSoTien(Number(e.target.value))} />
        <Select label="Phương thức" value={phuongThuc} onChange={(e) => setPhuongThuc(e.target.value)}>
          <option value="tien_mat">Tiền mặt</option>
          <option value="chuyen_khoan">Chuyển khoản</option>
          <option value="online">Online</option>
        </Select>
        {loi && <p className="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-600">{loi}</p>}
      </div>
    </Modal>
  );
}
