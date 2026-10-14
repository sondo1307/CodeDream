"use client";

import { useCallback, useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import { api } from "@/lib/api";
import { LopHoc, KhoaHoc, NguoiDung, KhungLich } from "@/lib/types";
import { Button, Input, Select, Badge, Spinner, EmptyState } from "@/components/ui";
import { Table, Th, Td, Tr } from "@/components/Table";
import { Modal } from "@/components/Modal";
import { tenThu } from "@/lib/format";
import { useAuth } from "@/lib/auth";

export default function LopHocPage() {
  const router = useRouter();
  const { coQuyen } = useAuth();
  const [ds, setDs] = useState<LopHoc[]>([]);
  const [loading, setLoading] = useState(true);
  const [mo, setMo] = useState(false);

  const tai = useCallback(() => {
    setLoading(true);
    api.get<LopHoc[]>("/lop-hoc").then((r) => setDs(r.data ?? [])).finally(() => setLoading(false));
  }, []);
  useEffect(() => tai(), [tai]);

  return (
    <div>
      <div className="mb-5 flex items-center justify-between">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Lớp học</h1>
          <p className="text-sm text-slate-500">Lớp cụ thể, lịch học & sĩ số.</p>
        </div>
        {coQuyen("lop_lich", "create") && <Button onClick={() => setMo(true)}>+ Mở lớp</Button>}
      </div>

      {loading ? (
        <Spinner />
      ) : ds.length === 0 ? (
        <EmptyState>Chưa có lớp nào. Hãy tạo khóa học trước rồi mở lớp.</EmptyState>
      ) : (
        <Table
          head={
            <tr>
              <Th>Tên lớp</Th>
              <Th>Khóa</Th>
              <Th>Giáo viên dạy</Th>
              <Th>Quản lý lớp</Th>
              <Th>Phòng</Th>
              <Th>Lịch</Th>
              <Th>Trạng thái</Th>
            </tr>
          }
        >
          {ds.map((l) => (
            <Tr key={l.id} onClick={() => router.push(`/lop-hoc/${l.id}`)}>
              <Td className="font-medium text-slate-800">{l.ten}</Td>
              <Td>{l.khoa_hoc?.ten || "—"}</Td>
              <Td>{l.giao_vien?.ho_ten || "—"}</Td>
              <Td>{l.quan_ly?.ho_ten || "—"}</Td>
              <Td>
                {l.hinh_thuc === "online" ? (
                  <span className="rounded bg-sky-100 px-1.5 py-0.5 text-xs font-medium text-sky-700">Online</span>
                ) : (
                  l.phong || "—"
                )}
              </Td>
              <Td className="text-xs">{(l.lich || []).map((k) => `${tenThu(k.thu)} ${k.gio_bat_dau}`).join(", ") || "—"}</Td>
              <Td>
                <Badge tt={l.trang_thai} />
              </Td>
            </Tr>
          ))}
        </Table>
      )}

      <TaoLopModal open={mo} onClose={() => setMo(false)} onDone={tai} />
    </div>
  );
}

function TaoLopModal({ open, onClose, onDone }: { open: boolean; onClose: () => void; onDone: () => void }) {
  const [khoas, setKhoas] = useState<KhoaHoc[]>([]);
  const [gvs, setGvs] = useState<NguoiDung[]>([]);
  const [qls, setQls] = useState<NguoiDung[]>([]);
  const [f, setF] = useState({
    khoa_hoc_id: "",
    ten: "",
    giao_vien_id: "",
    quan_ly_id: "",
    hinh_thuc: "offline",
    phong: "",
    link_hoc: "",
    si_so_toi_da: 12,
    ngay_bat_dau: "",
    ngay_ket_thuc: "",
  });
  const [lich, setLich] = useState<KhungLich[]>([{ thu: 1, gio_bat_dau: "18:00", gio_ket_thuc: "19:30" }]);
  const [loi, setLoi] = useState("");
  const [luu, setLuu] = useState(false);

  useEffect(() => {
    if (!open) return;
    api.get<KhoaHoc[]>("/khoa-hoc").then((r) => setKhoas(r.data ?? []));
    api.get<NguoiDung[]>("/auth/nhan-vien?vai_tro=giao_vien").then((r) => setGvs(r.data ?? []));
    api.get<NguoiDung[]>("/auth/nhan-vien?vai_tro=quan_ly").then((r) => setQls(r.data ?? []));
  }, [open]);

  function doiKhung(i: number, patch: Partial<KhungLich>) {
    setLich((prev) => prev.map((k, idx) => (idx === i ? { ...k, ...patch } : k)));
  }

  async function submit() {
    setLoi("");
    setLuu(true);
    try {
      await api.post("/lop-hoc", {
        ...f,
        si_so_toi_da: Number(f.si_so_toi_da),
        giao_vien_id: f.giao_vien_id || "",
        ngay_bat_dau: f.ngay_bat_dau ? new Date(f.ngay_bat_dau).toISOString() : null,
        ngay_ket_thuc: f.ngay_ket_thuc ? new Date(f.ngay_ket_thuc).toISOString() : null,
        lich,
      });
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
      title="Mở lớp học"
      footer={
        <>
          <Button variant="secondary" onClick={onClose}>
            Hủy
          </Button>
          <Button onClick={submit} disabled={luu || !f.ten || !f.khoa_hoc_id}>
            {luu ? "Đang lưu..." : "Lưu"}
          </Button>
        </>
      }
    >
      <div className="space-y-3">
        <Select label="Khóa học *" value={f.khoa_hoc_id} onChange={(e) => setF({ ...f, khoa_hoc_id: e.target.value })}>
          <option value="">— Chọn khóa —</option>
          {khoas.map((k) => (
            <option key={k.id} value={k.id}>
              {k.ten} ({k.so_buoi} buổi)
            </option>
          ))}
        </Select>
        <Input label="Tên lớp *" value={f.ten} onChange={(e) => setF({ ...f, ten: e.target.value })} />
        <div className="grid grid-cols-2 gap-3">
          <Select label="Giáo viên dạy" value={f.giao_vien_id} onChange={(e) => setF({ ...f, giao_vien_id: e.target.value })}>
            <option value="">— Chưa gán —</option>
            {gvs.map((g) => (
              <option key={g.id} value={g.id}>
                {g.ho_ten}
              </option>
            ))}
          </Select>
          <Select label="Quản lý lớp" value={f.quan_ly_id} onChange={(e) => setF({ ...f, quan_ly_id: e.target.value })}>
            <option value="">— Chưa gán —</option>
            {qls.map((q) => (
              <option key={q.id} value={q.id}>
                {q.ho_ten}
              </option>
            ))}
          </Select>
        </div>
        <div className="grid grid-cols-2 gap-3">
          <Select label="Hình thức học" value={f.hinh_thuc} onChange={(e) => setF({ ...f, hinh_thuc: e.target.value })}>
            <option value="offline">Offline (tại trung tâm)</option>
            <option value="online">Online</option>
          </Select>
          {f.hinh_thuc === "online" ? (
            <Input label="Link học" value={f.link_hoc} onChange={(e) => setF({ ...f, link_hoc: e.target.value })} placeholder="https://meet.google.com/..." />
          ) : (
            <Input label="Phòng học" value={f.phong} onChange={(e) => setF({ ...f, phong: e.target.value })} />
          )}
        </div>
        <div className="grid grid-cols-3 gap-3">
          <Input label="Sĩ số tối đa" type="number" value={f.si_so_toi_da} onChange={(e) => setF({ ...f, si_so_toi_da: Number(e.target.value) })} />
          <Input label="Ngày bắt đầu" type="date" value={f.ngay_bat_dau} onChange={(e) => setF({ ...f, ngay_bat_dau: e.target.value })} />
          <Input label="Ngày kết thúc" type="date" value={f.ngay_ket_thuc} onChange={(e) => setF({ ...f, ngay_ket_thuc: e.target.value })} />
        </div>

        <div>
          <div className="mb-1 flex items-center justify-between">
            <span className="text-sm font-medium text-slate-700">Lịch lặp theo tuần</span>
            <button
              type="button"
              className="text-sm text-brand hover:underline"
              onClick={() => setLich([...lich, { thu: 1, gio_bat_dau: "18:00", gio_ket_thuc: "19:30" }])}
            >
              + Thêm khung
            </button>
          </div>
          <div className="space-y-2">
            {lich.map((k, i) => (
              <div key={i} className="flex items-center gap-2">
                <select
                  className="rounded-lg border border-slate-300 px-2 py-1.5 text-sm"
                  value={k.thu}
                  onChange={(e) => doiKhung(i, { thu: Number(e.target.value) })}
                >
                  {[1, 2, 3, 4, 5, 6, 7].map((t) => (
                    <option key={t} value={t}>
                      {tenThu(t)}
                    </option>
                  ))}
                </select>
                <input type="time" className="rounded-lg border border-slate-300 px-2 py-1.5 text-sm" value={k.gio_bat_dau} onChange={(e) => doiKhung(i, { gio_bat_dau: e.target.value })} />
                <span className="text-slate-400">→</span>
                <input type="time" className="rounded-lg border border-slate-300 px-2 py-1.5 text-sm" value={k.gio_ket_thuc} onChange={(e) => doiKhung(i, { gio_ket_thuc: e.target.value })} />
                {lich.length > 1 && (
                  <button type="button" className="text-red-500 hover:text-red-700" onClick={() => setLich(lich.filter((_, idx) => idx !== i))}>
                    ✕
                  </button>
                )}
              </div>
            ))}
          </div>
        </div>
        {loi && <p className="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-600">{loi}</p>}
      </div>
    </Modal>
  );
}
