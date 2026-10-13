"use client";

import { useCallback, useEffect, useState } from "react";
import { api, qs } from "@/lib/api";
import { Lead } from "@/lib/types";
import { Button, Input, Select, Textarea, Badge, Spinner, EmptyState, Card } from "@/components/ui";
import { Table, Th, Td, Tr } from "@/components/Table";
import { Modal } from "@/components/Modal";
import { nhan } from "@/lib/format";

interface Pheu {
  tong: number;
  da_chot: number;
  ty_le_chuyen_doi: number;
  pheu: { trang_thai: string; so_luong: number }[];
}

export default function CRMPage() {
  const [ds, setDs] = useState<Lead[]>([]);
  const [pheu, setPheu] = useState<Pheu | null>(null);
  const [trangThai, setTrangThai] = useState("");
  const [loading, setLoading] = useState(true);
  const [mo, setMo] = useState(false);

  const tai = useCallback(() => {
    setLoading(true);
    Promise.all([
      api.get<Lead[]>("/crm/leads" + qs({ trang_thai: trangThai })),
      api.get<Pheu>("/crm/pheu"),
    ])
      .then(([l, p]) => {
        setDs(l.data ?? []);
        setPheu(p.data ?? null);
      })
      .finally(() => setLoading(false));
  }, [trangThai]);
  useEffect(() => tai(), [tai]);

  async function doiTrangThai(id: string, tt: string) {
    await api.put(`/crm/leads/${id}`, { trang_thai: tt });
    tai();
  }

  async function chot(id: string) {
    if (!confirm("Chốt lead này thành học viên?")) return;
    await api.post(`/crm/leads/${id}/chot`, {});
    tai();
  }

  return (
    <div>
      <div className="mb-5 flex items-center justify-between">
        <div>
          <h1 className="text-xl font-bold text-slate-800">CRM & Sale</h1>
          <p className="text-sm text-slate-500">Quản lý khách tiềm năng & phễu chuyển đổi.</p>
        </div>
        <Button onClick={() => setMo(true)}>+ Thêm lead</Button>
      </div>

      {pheu && (
        <div className="mb-4 grid grid-cols-2 gap-4 sm:grid-cols-4">
          <Card><div className="text-sm text-slate-500">Tổng lead</div><div className="mt-1 text-2xl font-bold">{pheu.tong}</div></Card>
          <Card><div className="text-sm text-slate-500">Đã chốt</div><div className="mt-1 text-2xl font-bold text-green-600">{pheu.da_chot}</div></Card>
          <Card><div className="text-sm text-slate-500">Tỷ lệ chuyển đổi</div><div className="mt-1 text-2xl font-bold text-brand">{pheu.ty_le_chuyen_doi.toFixed(1)}%</div></Card>
        </div>
      )}

      <div className="mb-4">
        <Select value={trangThai} onChange={(e) => setTrangThai(e.target.value)} className="w-48">
          <option value="">Tất cả trạng thái</option>
          <option value="moi">Mới</option>
          <option value="dang_tu_van">Đang tư vấn</option>
          <option value="hoc_thu">Học thử</option>
          <option value="chot">Đã chốt</option>
          <option value="mat">Mất</option>
        </Select>
      </div>

      {loading ? (
        <Spinner />
      ) : ds.length === 0 ? (
        <EmptyState>Chưa có lead nào.</EmptyState>
      ) : (
        <Table head={<tr><Th>Tên</Th><Th>Điện thoại</Th><Th>Nguồn</Th><Th>Quan tâm</Th><Th>Trạng thái</Th><Th></Th></tr>}>
          {ds.map((l) => (
            <Tr key={l.id}>
              <Td className="font-medium text-slate-800">{l.ten}</Td>
              <Td>{l.so_dien_thoai}</Td>
              <Td>{l.nguon}</Td>
              <Td>{l.quan_tam || "—"}</Td>
              <Td>
                <select
                  value={l.trang_thai}
                  onChange={(e) => doiTrangThai(l.id, e.target.value)}
                  disabled={l.trang_thai === "chot"}
                  className="rounded-md border border-slate-200 px-2 py-1 text-xs"
                >
                  {["moi", "dang_tu_van", "hoc_thu", "chot", "mat"].map((t) => (
                    <option key={t} value={t}>{nhan(t)}</option>
                  ))}
                </select>
              </Td>
              <Td className="text-right">
                {l.trang_thai !== "chot" && <Button variant="secondary" onClick={() => chot(l.id)}>Chốt</Button>}
                {l.trang_thai === "chot" && <Badge tt="chot" />}
              </Td>
            </Tr>
          ))}
        </Table>
      )}

      <TaoLeadModal open={mo} onClose={() => setMo(false)} onDone={tai} />
    </div>
  );
}

function TaoLeadModal({ open, onClose, onDone }: { open: boolean; onClose: () => void; onDone: () => void }) {
  const [f, setF] = useState({ ten: "", so_dien_thoai: "", nguon: "form", quan_tam: "", ghi_chu: "" });
  const [loi, setLoi] = useState("");
  const [luu, setLuu] = useState(false);

  async function submit() {
    setLoi("");
    setLuu(true);
    try {
      await api.post("/crm/leads", f);
      setF({ ten: "", so_dien_thoai: "", nguon: "form", quan_tam: "", ghi_chu: "" });
      onClose();
      onDone();
    } catch (e) {
      setLoi(e instanceof Error ? e.message : "Lỗi");
    } finally {
      setLuu(false);
    }
  }

  return (
    <Modal open={open} onClose={onClose} title="Thêm lead" footer={<><Button variant="secondary" onClick={onClose}>Hủy</Button><Button onClick={submit} disabled={luu || !f.ten || !f.so_dien_thoai}>{luu ? "Đang lưu..." : "Lưu"}</Button></>}>
      <div className="space-y-3">
        <Input label="Tên *" value={f.ten} onChange={(e) => setF({ ...f, ten: e.target.value })} autoFocus />
        <Input label="Số điện thoại *" value={f.so_dien_thoai} onChange={(e) => setF({ ...f, so_dien_thoai: e.target.value })} />
        <div className="grid grid-cols-2 gap-3">
          <Select label="Nguồn" value={f.nguon} onChange={(e) => setF({ ...f, nguon: e.target.value })}>
            <option value="form">Form</option>
            <option value="ads">Ads</option>
            <option value="thu_cong">Thủ công</option>
            <option value="referral">Giới thiệu</option>
          </Select>
          <Input label="Quan tâm" value={f.quan_tam} onChange={(e) => setF({ ...f, quan_tam: e.target.value })} placeholder="Python..." />
        </div>
        <Textarea label="Ghi chú" rows={2} value={f.ghi_chu} onChange={(e) => setF({ ...f, ghi_chu: e.target.value })} />
        {loi && <p className="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-600">{loi}</p>}
      </div>
    </Modal>
  );
}
