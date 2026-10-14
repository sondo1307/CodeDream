"use client";

import { useCallback, useEffect, useState } from "react";
import { api } from "@/lib/api";
import { Card, Button, Input, Select, Spinner, EmptyState, Badge } from "@/components/ui";
import { Table, Th, Td } from "@/components/Table";
import { Modal } from "@/components/Modal";
import { dinhDangTien } from "@/lib/format";
import { useAuth } from "@/lib/auth";

interface GiaoVien {
  id: string;
  ho_ten: string;
  so_dien_thoai: string;
  email: string;
  trang_thai: string;
  luong_moi_buoi: number;
  so_lop_dang_day: number;
}

export default function GiaoVienPage() {
  const { user } = useAuth();
  const [ds, setDs] = useState<GiaoVien[]>([]);
  const [loading, setLoading] = useState(true);
  const [moTao, setMoTao] = useState(false);
  const [sua, setSua] = useState<GiaoVien | null>(null);

  const tai = useCallback(() => {
    setLoading(true);
    api.get<GiaoVien[]>("/giao-vien").then((r) => setDs(r.data ?? [])).finally(() => setLoading(false));
  }, []);
  useEffect(() => tai(), [tai]);

  const roles = (user?.vai_tros || []).map((v) => v.ma);
  const quanTri = roles.includes("admin") || roles.includes("le_tan_ke_toan"); // được xem lương & CRUD

  async function xoa(g: GiaoVien) {
    if (!confirm(`Xóa giáo viên "${g.ho_ten}"?`)) return;
    await api.del(`/giao-vien/${g.id}`);
    tai();
  }

  return (
    <div>
      <div className="mb-4 flex items-center justify-between">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Thông tin giáo viên</h1>
          <p className="text-sm text-slate-500">Danh sách giáo viên và số lớp đang phụ trách.</p>
        </div>
        {quanTri && <Button onClick={() => setMoTao(true)}>+ Thêm giáo viên</Button>}
      </div>

      <div className="mb-4 grid grid-cols-2 gap-4 sm:grid-cols-3">
        <Card>
          <div className="text-sm text-slate-500">Tổng giáo viên</div>
          <div className="mt-1 text-2xl font-bold text-slate-800">{ds.length}</div>
        </Card>
        <Card>
          <div className="text-sm text-slate-500">Đang phụ trách lớp</div>
          <div className="mt-1 text-2xl font-bold text-slate-800">{ds.filter((g) => g.so_lop_dang_day > 0).length}</div>
        </Card>
      </div>

      {loading ? (
        <Spinner />
      ) : ds.length === 0 ? (
        <EmptyState>Chưa có giáo viên nào.</EmptyState>
      ) : (
        <Table
          head={
            <tr>
              <Th>Họ tên</Th>
              <Th>Điện thoại</Th>
              <Th>Email</Th>
              <Th className="text-right">Số lớp đang dạy</Th>
              {quanTri && <Th className="text-right">Đơn giá/buổi</Th>}
              <Th>Trạng thái</Th>
              {quanTri && <Th></Th>}
            </tr>
          }
        >
          {ds.map((g) => (
            <tr key={g.id} className="hover:bg-slate-50">
              <Td className="font-medium text-slate-800">{g.ho_ten}</Td>
              <Td>{g.so_dien_thoai || "—"}</Td>
              <Td>{g.email || "—"}</Td>
              <Td className="text-right">{g.so_lop_dang_day}</Td>
              {quanTri && <Td className="text-right">{dinhDangTien(g.luong_moi_buoi)}</Td>}
              <Td><Badge tt={g.trang_thai} /></Td>
              {quanTri && (
                <Td className="text-right">
                  <div className="flex justify-end gap-2">
                    <Button variant="secondary" onClick={() => setSua(g)}>Sửa</Button>
                    <Button variant="danger" onClick={() => xoa(g)}>Xóa</Button>
                  </div>
                </Td>
              )}
            </tr>
          ))}
        </Table>
      )}

      {moTao && <TaoGVModal onClose={() => setMoTao(false)} onDone={tai} />}
      {sua && <SuaGVModal gv={sua} onClose={() => setSua(null)} onDone={tai} />}
    </div>
  );
}

function TaoGVModal({ onClose, onDone }: { onClose: () => void; onDone: () => void }) {
  const [f, setF] = useState({ ho_ten: "", so_dien_thoai: "", email: "", mat_khau: "", luong_moi_buoi: 200000 });
  const [loi, setLoi] = useState("");
  const [luu, setLuu] = useState(false);

  async function submit() {
    setLoi("");
    setLuu(true);
    try {
      await api.post("/giao-vien", { ...f, luong_moi_buoi: Number(f.luong_moi_buoi) });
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
      open
      onClose={onClose}
      title="Thêm giáo viên"
      footer={
        <>
          <Button variant="secondary" onClick={onClose}>Hủy</Button>
          <Button onClick={submit} disabled={luu || !f.ho_ten || !f.so_dien_thoai || f.mat_khau.length < 6}>
            {luu ? "Đang lưu..." : "Lưu"}
          </Button>
        </>
      }
    >
      <div className="space-y-3">
        <Input label="Họ tên *" value={f.ho_ten} onChange={(e) => setF({ ...f, ho_ten: e.target.value })} autoFocus />
        <div className="grid grid-cols-2 gap-3">
          <Input label="Số điện thoại (dùng đăng nhập) *" value={f.so_dien_thoai} onChange={(e) => setF({ ...f, so_dien_thoai: e.target.value })} />
          <Input label="Email" type="email" value={f.email} onChange={(e) => setF({ ...f, email: e.target.value })} />
        </div>
        <div className="grid grid-cols-2 gap-3">
          <Input label="Mật khẩu (≥ 6 ký tự) *" type="password" value={f.mat_khau} onChange={(e) => setF({ ...f, mat_khau: e.target.value })} />
          <Input label="Đơn giá/buổi (₫)" type="number" value={f.luong_moi_buoi} onChange={(e) => setF({ ...f, luong_moi_buoi: Number(e.target.value) })} />
        </div>
        {loi && <p className="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-600">{loi}</p>}
      </div>
    </Modal>
  );
}

function SuaGVModal({ gv, onClose, onDone }: { gv: GiaoVien; onClose: () => void; onDone: () => void }) {
  const [f, setF] = useState({
    ho_ten: gv.ho_ten,
    so_dien_thoai: gv.so_dien_thoai,
    email: gv.email,
    trang_thai: gv.trang_thai,
    luong_moi_buoi: gv.luong_moi_buoi,
    mat_khau_moi: "",
  });
  const [loi, setLoi] = useState("");
  const [luu, setLuu] = useState(false);

  async function submit() {
    setLoi("");
    setLuu(true);
    try {
      await api.put(`/giao-vien/${gv.id}`, {
        ho_ten: f.ho_ten,
        so_dien_thoai: f.so_dien_thoai,
        email: f.email,
        trang_thai: f.trang_thai,
        luong_moi_buoi: Number(f.luong_moi_buoi),
        mat_khau_moi: f.mat_khau_moi || undefined,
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
      open
      onClose={onClose}
      title="Sửa giáo viên"
      footer={
        <>
          <Button variant="secondary" onClick={onClose}>Hủy</Button>
          <Button onClick={submit} disabled={luu || !f.ho_ten}>{luu ? "Đang lưu..." : "Lưu"}</Button>
        </>
      }
    >
      <div className="space-y-3">
        <Input label="Họ tên *" value={f.ho_ten} onChange={(e) => setF({ ...f, ho_ten: e.target.value })} />
        <div className="grid grid-cols-2 gap-3">
          <Input label="Số điện thoại" value={f.so_dien_thoai} onChange={(e) => setF({ ...f, so_dien_thoai: e.target.value })} />
          <Input label="Email" type="email" value={f.email} onChange={(e) => setF({ ...f, email: e.target.value })} />
        </div>
        <div className="grid grid-cols-2 gap-3">
          <Input label="Đơn giá/buổi (₫)" type="number" value={f.luong_moi_buoi} onChange={(e) => setF({ ...f, luong_moi_buoi: Number(e.target.value) })} />
          <Select label="Trạng thái" value={f.trang_thai} onChange={(e) => setF({ ...f, trang_thai: e.target.value })}>
            <option value="active">Hoạt động</option>
            <option value="locked">Khóa</option>
            <option value="inactive">Ngừng</option>
          </Select>
        </div>
        <Input label="Đặt lại mật khẩu (để trống nếu không đổi)" type="password" value={f.mat_khau_moi} onChange={(e) => setF({ ...f, mat_khau_moi: e.target.value })} />
        {loi && <p className="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-600">{loi}</p>}
      </div>
    </Modal>
  );
}
