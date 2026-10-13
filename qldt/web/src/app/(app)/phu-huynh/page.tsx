"use client";

import { useCallback, useEffect, useState } from "react";
import { api, qs } from "@/lib/api";
import { PhuHuynh, HocVien, PhanTrang } from "@/lib/types";
import { Button, Input, Select, Spinner, EmptyState } from "@/components/ui";
import { Table, Th, Td, Tr, Pagination } from "@/components/Table";
import { Modal } from "@/components/Modal";
import { useAuth } from "@/lib/auth";

export default function PhuHuynhPage() {
  const { coQuyen } = useAuth();
  const [ds, setDs] = useState<PhuHuynh[]>([]);
  const [pt, setPt] = useState<PhanTrang>({ tong: 0, trang: 1, kich_thuoc: 20 });
  const [tuKhoa, setTuKhoa] = useState("");
  const [trang, setTrang] = useState(1);
  const [loading, setLoading] = useState(true);
  const [mo, setMo] = useState(false);

  const tai = useCallback(() => {
    setLoading(true);
    api
      .get<PhuHuynh[]>("/phu-huynh" + qs({ tu_khoa: tuKhoa, trang }))
      .then((r) => {
        setDs(r.data ?? []);
        if (r.phan_trang) setPt(r.phan_trang);
      })
      .finally(() => setLoading(false));
  }, [tuKhoa, trang]);
  useEffect(() => tai(), [tai]);

  return (
    <div>
      <div className="mb-5 flex items-center justify-between">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Phụ huynh</h1>
          <p className="text-sm text-slate-500">Liên hệ phụ huynh & liên kết con.</p>
        </div>
        {coQuyen("hoc_vien", "create") && <Button onClick={() => setMo(true)}>+ Thêm phụ huynh</Button>}
      </div>

      <form
        className="mb-4"
        onSubmit={(e) => {
          e.preventDefault();
          setTrang(1);
          tai();
        }}
      >
        <Input placeholder="Tìm theo tên hoặc số điện thoại..." value={tuKhoa} onChange={(e) => setTuKhoa(e.target.value)} />
      </form>

      {loading ? (
        <Spinner />
      ) : ds.length === 0 ? (
        <EmptyState>Chưa có phụ huynh nào.</EmptyState>
      ) : (
        <>
          <Table head={<tr><Th>Họ tên</Th><Th>Điện thoại</Th><Th>Quan hệ</Th><Th>Con</Th></tr>}>
            {ds.map((p) => (
              <Tr key={p.id}>
                <Td className="font-medium text-slate-800">{p.ho_ten}</Td>
                <Td>{p.so_dien_thoai}</Td>
                <Td>{p.quan_he || "—"}</Td>
                <Td>{(p.hoc_viens || []).map((h) => h.ho_ten).join(", ") || "—"}</Td>
              </Tr>
            ))}
          </Table>
          <Pagination trang={pt.trang} kichThuoc={pt.kich_thuoc} tong={pt.tong} onChange={setTrang} />
        </>
      )}

      <TaoPHModal open={mo} onClose={() => setMo(false)} onDone={tai} />
    </div>
  );
}

function TaoPHModal({ open, onClose, onDone }: { open: boolean; onClose: () => void; onDone: () => void }) {
  const [f, setF] = useState({ ho_ten: "", so_dien_thoai: "", quan_he: "me", email: "", tao_tai_khoan: false, mat_khau: "" });
  const [hvs, setHvs] = useState<HocVien[]>([]);
  const [conIds, setConIds] = useState<string[]>([]);
  const [loi, setLoi] = useState("");
  const [luu, setLuu] = useState(false);

  useEffect(() => {
    if (open) api.get<HocVien[]>("/hoc-vien" + qs({ kich_thuoc: 200 })).then((r) => setHvs(r.data ?? []));
  }, [open]);

  async function submit() {
    setLoi("");
    setLuu(true);
    try {
      await api.post("/phu-huynh", { ...f, hoc_vien_ids: conIds });
      setF({ ho_ten: "", so_dien_thoai: "", quan_he: "me", email: "", tao_tai_khoan: false, mat_khau: "" });
      setConIds([]);
      onClose();
      onDone();
    } catch (e) {
      setLoi(e instanceof Error ? e.message : "Lỗi");
    } finally {
      setLuu(false);
    }
  }

  return (
    <Modal open={open} onClose={onClose} title="Thêm phụ huynh" footer={<><Button variant="secondary" onClick={onClose}>Hủy</Button><Button onClick={submit} disabled={luu || !f.ho_ten || !f.so_dien_thoai}>{luu ? "Đang lưu..." : "Lưu"}</Button></>}>
      <div className="space-y-3">
        <Input label="Họ tên *" value={f.ho_ten} onChange={(e) => setF({ ...f, ho_ten: e.target.value })} autoFocus />
        <div className="grid grid-cols-2 gap-3">
          <Input label="Số điện thoại *" value={f.so_dien_thoai} onChange={(e) => setF({ ...f, so_dien_thoai: e.target.value })} />
          <Select label="Quan hệ" value={f.quan_he} onChange={(e) => setF({ ...f, quan_he: e.target.value })}>
            <option value="me">Mẹ</option>
            <option value="bo">Bố</option>
            <option value="nguoi_giam_ho">Người giám hộ</option>
          </Select>
        </div>
        <label className="block">
          <span className="mb-1 block text-sm font-medium text-slate-700">Liên kết con (học viên)</span>
          <select
            multiple
            value={conIds}
            onChange={(e) => setConIds(Array.from(e.target.selectedOptions).map((o) => o.value))}
            className="h-28 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
          >
            {hvs.map((h) => (
              <option key={h.id} value={h.id}>{h.ho_ten}</option>
            ))}
          </select>
          <span className="mt-1 block text-xs text-slate-400">Giữ Ctrl/Cmd để chọn nhiều con.</span>
        </label>
        <label className="flex items-center gap-2 text-sm text-slate-700">
          <input type="checkbox" checked={f.tao_tai_khoan} onChange={(e) => setF({ ...f, tao_tai_khoan: e.target.checked })} />
          Tạo tài khoản đăng nhập app cho phụ huynh
        </label>
        {f.tao_tai_khoan && <Input label="Mật khẩu (tối thiểu 6 ký tự)" type="password" value={f.mat_khau} onChange={(e) => setF({ ...f, mat_khau: e.target.value })} />}
        {loi && <p className="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-600">{loi}</p>}
      </div>
    </Modal>
  );
}
