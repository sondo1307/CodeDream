"use client";

import { useCallback, useEffect, useState } from "react";
import { api } from "@/lib/api";
import { KhoaHoc } from "@/lib/types";
import { Button, Input, Textarea, Select, Spinner, EmptyState, Badge, Card } from "@/components/ui";
import { Table, Th, Td, Tr } from "@/components/Table";
import { Modal } from "@/components/Modal";
import { dinhDangTien } from "@/lib/format";
import { useAuth } from "@/lib/auth";

export default function KhoaHocPage() {
  const { coQuyen } = useAuth();
  const [ds, setDs] = useState<KhoaHoc[]>([]);
  const [loading, setLoading] = useState(true);
  const [mo, setMo] = useState(false);
  const [chiTiet, setChiTiet] = useState<KhoaHoc | null>(null);

  const tai = useCallback(() => {
    setLoading(true);
    api.get<KhoaHoc[]>("/khoa-hoc").then((r) => setDs(r.data ?? [])).finally(() => setLoading(false));
  }, []);
  useEffect(() => tai(), [tai]);

  return (
    <div>
      <div className="mb-5 flex items-center justify-between">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Khóa học</h1>
          <p className="text-sm text-slate-500">Chương trình & bảng giá. Nhấp vào một khóa để xem/sửa.</p>
        </div>
        {coQuyen("lop_lich", "create") && <Button onClick={() => setMo(true)}>+ Thêm khóa</Button>}
      </div>

      {loading ? (
        <Spinner />
      ) : ds.length === 0 ? (
        <EmptyState>Chưa có khóa học nào.</EmptyState>
      ) : (
        <Table
          head={
            <tr>
              <Th>Tên khóa</Th>
              <Th>Môn</Th>
              <Th>Cấp độ</Th>
              <Th className="text-right">Số buổi</Th>
              <Th className="text-right">Học phí</Th>
              <Th>Trạng thái</Th>
            </tr>
          }
        >
          {ds.map((kh) => (
            <Tr key={kh.id} onClick={() => setChiTiet(kh)}>
              <Td className="font-medium text-slate-800">{kh.ten}</Td>
              <Td>{kh.mon || "—"}</Td>
              <Td>{kh.cap_do || "—"}</Td>
              <Td className="text-right">{kh.so_buoi}</Td>
              <Td className="text-right">{dinhDangTien(kh.hoc_phi)}</Td>
              <Td>{kh.kich_hoat ? <Badge tt="active" /> : <Badge tt="locked" />}</Td>
            </Tr>
          ))}
        </Table>
      )}

      <TaoKhoaModal open={mo} onClose={() => setMo(false)} onDone={tai} />
      {chiTiet && <KhoaHocDetailModal khoa={chiTiet} onClose={() => setChiTiet(null)} onDone={tai} />}
    </div>
  );
}

function TaoKhoaModal({ open, onClose, onDone }: { open: boolean; onClose: () => void; onDone: () => void }) {
  const [f, setF] = useState({ ten: "", mon: "", cap_do: "", so_buoi: 8, hoc_phi: 0, mo_ta: "" });
  const [loi, setLoi] = useState("");
  const [luu, setLuu] = useState(false);

  async function submit() {
    setLoi("");
    setLuu(true);
    try {
      await api.post("/khoa-hoc", { ...f, so_buoi: Number(f.so_buoi), hoc_phi: Number(f.hoc_phi) });
      setF({ ten: "", mon: "", cap_do: "", so_buoi: 8, hoc_phi: 0, mo_ta: "" });
      onClose();
      onDone();
    } catch (e) {
      setLoi(e instanceof Error ? e.message : "Lỗi");
    } finally {
      setLuu(false);
    }
  }

  return (
    <Modal
      open={open}
      onClose={onClose}
      title="Thêm khóa học"
      footer={
        <>
          <Button variant="secondary" onClick={onClose}>
            Hủy
          </Button>
          <Button onClick={submit} disabled={luu || !f.ten}>
            {luu ? "Đang lưu..." : "Lưu"}
          </Button>
        </>
      }
    >
      <div className="space-y-3">
        <Input label="Tên khóa *" value={f.ten} onChange={(e) => setF({ ...f, ten: e.target.value })} autoFocus />
        <div className="grid grid-cols-2 gap-3">
          <Input label="Môn" value={f.mon} onChange={(e) => setF({ ...f, mon: e.target.value })} placeholder="Scratch, Python..." />
          <Input label="Cấp độ" value={f.cap_do} onChange={(e) => setF({ ...f, cap_do: e.target.value })} placeholder="Cơ bản..." />
        </div>
        <div className="grid grid-cols-2 gap-3">
          <Input label="Số buổi" type="number" value={f.so_buoi} onChange={(e) => setF({ ...f, so_buoi: Number(e.target.value) })} />
          <Input label="Học phí (₫)" type="number" value={f.hoc_phi} onChange={(e) => setF({ ...f, hoc_phi: Number(e.target.value) })} />
        </div>
        <Textarea label="Mô tả" rows={3} value={f.mo_ta} onChange={(e) => setF({ ...f, mo_ta: e.target.value })} />
        {loi && <p className="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-600">{loi}</p>}
      </div>
    </Modal>
  );
}

function KhoaHocDetailModal({ khoa, onClose, onDone }: { khoa: KhoaHoc; onClose: () => void; onDone: () => void }) {
  const { coQuyen } = useAuth();
  const [sua, setSua] = useState(false);
  const [f, setF] = useState({
    ten: khoa.ten,
    mon: khoa.mon || "",
    cap_do: khoa.cap_do || "",
    so_buoi: khoa.so_buoi,
    hoc_phi: khoa.hoc_phi,
    mo_ta: khoa.mo_ta || "",
    kich_hoat: khoa.kich_hoat,
  });
  const [loi, setLoi] = useState("");
  const [luu, setLuu] = useState(false);

  async function submit() {
    setLoi("");
    setLuu(true);
    try {
      await api.put(`/khoa-hoc/${khoa.id}`, { ...f, so_buoi: Number(f.so_buoi), hoc_phi: Number(f.hoc_phi) });
      setSua(false);
      onClose();
      onDone();
    } catch (e) {
      setLoi(e instanceof Error ? e.message : "Lỗi");
    } finally {
      setLuu(false);
    }
  }

  const coQuyenSua = coQuyen("lop_lich", "update");

  return (
    <Modal
      open
      onClose={onClose}
      title={sua ? "Sửa khóa học" : "Thông tin khóa học"}
      size="lg"
      footer={
        sua ? (
          <>
            <Button variant="secondary" onClick={() => setSua(false)}>Hủy</Button>
            <Button onClick={submit} disabled={luu || !f.ten}>{luu ? "Đang lưu..." : "Lưu"}</Button>
          </>
        ) : (
          <>
            <Button variant="secondary" onClick={onClose}>Đóng</Button>
            {coQuyenSua && <Button onClick={() => setSua(true)}>✎ Sửa</Button>}
          </>
        )
      }
    >
      {sua ? (
        <div className="space-y-3">
          <Input label="Tên khóa *" value={f.ten} onChange={(e) => setF({ ...f, ten: e.target.value })} />
          <div className="grid grid-cols-2 gap-3">
            <Input label="Môn" value={f.mon} onChange={(e) => setF({ ...f, mon: e.target.value })} />
            <Input label="Cấp độ" value={f.cap_do} onChange={(e) => setF({ ...f, cap_do: e.target.value })} />
            <Input label="Số buổi" type="number" value={f.so_buoi} onChange={(e) => setF({ ...f, so_buoi: Number(e.target.value) })} />
            <Input label="Học phí (₫)" type="number" value={f.hoc_phi} onChange={(e) => setF({ ...f, hoc_phi: Number(e.target.value) })} />
          </div>
          <Select label="Trạng thái" value={f.kich_hoat ? "1" : "0"} onChange={(e) => setF({ ...f, kich_hoat: e.target.value === "1" })}>
            <option value="1">Đang mở</option>
            <option value="0">Ngừng</option>
          </Select>
          <Textarea label="Mô tả" rows={3} value={f.mo_ta} onChange={(e) => setF({ ...f, mo_ta: e.target.value })} />
          {loi && <p className="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-600">{loi}</p>}
        </div>
      ) : (
        <div className="space-y-4">
          <div className="flex items-center gap-3">
            <h2 className="text-lg font-bold text-slate-800">{khoa.ten}</h2>
            {khoa.kich_hoat ? <Badge tt="active" /> : <Badge tt="locked" />}
          </div>
          <Card>
            <dl className="grid grid-cols-2 gap-x-4 gap-y-2 text-sm">
              <Row k="Môn" v={khoa.mon || "—"} />
              <Row k="Cấp độ" v={khoa.cap_do || "—"} />
              <Row k="Số buổi" v={String(khoa.so_buoi)} />
              <Row k="Học phí" v={dinhDangTien(khoa.hoc_phi)} />
            </dl>
          </Card>
          <div>
            <div className="mb-1 text-sm font-semibold text-slate-600">Mô tả</div>
            <p className="text-sm text-slate-600">{khoa.mo_ta || "—"}</p>
          </div>
        </div>
      )}
    </Modal>
  );
}

function Row({ k, v }: { k: string; v: string }) {
  return (
    <div className="flex justify-between gap-3">
      <dt className="text-slate-400">{k}</dt>
      <dd className="font-medium text-slate-700">{v}</dd>
    </div>
  );
}
