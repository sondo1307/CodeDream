"use client";

import { useCallback, useEffect, useState } from "react";
import { api, qs } from "@/lib/api";
import { HocVien, PhanTrang } from "@/lib/types";
import { Button, Input, Select, Badge, Spinner, EmptyState } from "@/components/ui";
import { Table, Th, Td, Tr, Pagination } from "@/components/Table";
import { Modal } from "@/components/Modal";
import { layBo, layMe } from "@/lib/hocvien";
import HocVienDetail from "@/components/HocVienDetail";
import { useAuth } from "@/lib/auth";

export default function HocVienPage() {
  const { coQuyen } = useAuth();
  const [ds, setDs] = useState<HocVien[]>([]);
  const [pt, setPt] = useState<PhanTrang>({ tong: 0, trang: 1, kich_thuoc: 20 });
  const [tuKhoa, setTuKhoa] = useState("");
  const [trangThai, setTrangThai] = useState("");
  const [trang, setTrang] = useState(1);
  const [loading, setLoading] = useState(true);
  const [moTao, setMoTao] = useState(false);
  const [chiTietId, setChiTietId] = useState<string | null>(null);

  const taiDanhSach = useCallback(() => {
    setLoading(true);
    api
      .get<HocVien[]>("/hoc-vien" + qs({ tu_khoa: tuKhoa, trang_thai: trangThai, trang }))
      .then((r) => {
        setDs(r.data ?? []);
        if (r.phan_trang) setPt(r.phan_trang);
      })
      .finally(() => setLoading(false));
  }, [tuKhoa, trangThai, trang]);

  useEffect(() => {
    taiDanhSach();
  }, [taiDanhSach]);

  return (
    <div>
      <div className="mb-5 flex items-center justify-between">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Học viên</h1>
          <p className="text-sm text-slate-500">Nhấp đúp vào một dòng để xem chi tiết.</p>
        </div>
        {coQuyen("hoc_vien", "create") && <Button onClick={() => setMoTao(true)}>+ Thêm học viên</Button>}
      </div>

      <div className="mb-4 flex flex-wrap gap-3">
        <form
          className="flex-1"
          onSubmit={(e) => {
            e.preventDefault();
            setTrang(1);
            taiDanhSach();
          }}
        >
          <Input
            placeholder="Tìm theo tên, SĐT, email, TK OJ, trường, phụ huynh..."
            value={tuKhoa}
            onChange={(e) => setTuKhoa(e.target.value)}
          />
        </form>
        <Select
          value={trangThai}
          onChange={(e) => {
            setTrangThai(e.target.value);
            setTrang(1);
          }}
          className="w-44"
        >
          <option value="">Tất cả trạng thái</option>
          <option value="dang_hoc">Đang học</option>
          <option value="tiem_nang">Tiềm năng</option>
          <option value="bao_luu">Bảo lưu</option>
          <option value="nghi">Nghỉ</option>
        </Select>
      </div>

      {loading ? (
        <Spinner />
      ) : ds.length === 0 ? (
        <EmptyState>Không tìm thấy học viên phù hợp.</EmptyState>
      ) : (
        <>
          <Table
            head={
              <tr>
                <Th>Họ tên</Th>
                <Th>SĐT học viên</Th>
                <Th>Email</Th>
                <Th>TK oj.codedream</Th>
                <Th>Bố</Th>
                <Th>SĐT bố</Th>
                <Th>Mẹ</Th>
                <Th>SĐT mẹ</Th>
                <Th>Trạng thái</Th>
              </tr>
            }
          >
            {ds.map((hv) => {
              const bo = layBo(hv);
              const me = layMe(hv);
              return (
                <tr
                  key={hv.id}
                  onDoubleClick={() => setChiTietId(hv.id)}
                  className="cursor-pointer select-none hover:bg-slate-50"
                  title="Nhấp đúp để xem chi tiết"
                >
                  <Td className="font-medium text-slate-800">{hv.ho_ten}</Td>
                  <Td>{hv.so_dien_thoai || "—"}</Td>
                  <Td>{hv.email || "—"}</Td>
                  <Td>{hv.tai_khoan_oj || "—"}</Td>
                  <Td>{bo?.ho_ten || "—"}</Td>
                  <Td>{bo?.so_dien_thoai || "—"}</Td>
                  <Td>{me?.ho_ten || "—"}</Td>
                  <Td>{me?.so_dien_thoai || "—"}</Td>
                  <Td>
                    <Badge tt={hv.trang_thai} />
                  </Td>
                </tr>
              );
            })}
          </Table>
          <Pagination trang={pt.trang} kichThuoc={pt.kich_thuoc} tong={pt.tong} onChange={setTrang} />
        </>
      )}

      <TaoHocVienModal open={moTao} onClose={() => setMoTao(false)} onDone={taiDanhSach} />

      <Modal open={!!chiTietId} onClose={() => setChiTietId(null)} title="Chi tiết học viên" size="xl">
        {chiTietId && <HocVienDetail id={chiTietId} onUpdated={taiDanhSach} />}
      </Modal>
    </div>
  );
}

function TaoHocVienModal({ open, onClose, onDone }: { open: boolean; onClose: () => void; onDone: () => void }) {
  const [form, setForm] = useState({
    ho_ten: "",
    truong: "",
    so_dien_thoai: "",
    email: "",
    tai_khoan_oj: "",
    gioi_tinh: "",
    ngay_sinh: "",
    bo_ho_ten: "",
    bo_sdt: "",
    me_ho_ten: "",
    me_sdt: "",
  });
  const [loi, setLoi] = useState("");
  const [luu, setLuu] = useState(false);

  async function submit() {
    setLoi("");
    setLuu(true);
    try {
      await api.post("/hoc-vien", {
        ...form,
        ngay_sinh: form.ngay_sinh ? new Date(form.ngay_sinh).toISOString() : null,
      });
      setForm({ ho_ten: "", truong: "", so_dien_thoai: "", email: "", tai_khoan_oj: "", gioi_tinh: "", ngay_sinh: "", bo_ho_ten: "", bo_sdt: "", me_ho_ten: "", me_sdt: "" });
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
      title="Thêm học viên"
      footer={
        <>
          <Button variant="secondary" onClick={onClose}>
            Hủy
          </Button>
          <Button onClick={submit} disabled={luu || !form.ho_ten}>
            {luu ? "Đang lưu..." : "Lưu"}
          </Button>
        </>
      }
    >
      <div className="space-y-3">
        <Input label="Họ tên học viên *" value={form.ho_ten} onChange={(e) => setForm({ ...form, ho_ten: e.target.value })} autoFocus />
        <div className="grid grid-cols-2 gap-3">
          <Input label="Trường" value={form.truong} onChange={(e) => setForm({ ...form, truong: e.target.value })} />
          <Input label="SĐT học viên" value={form.so_dien_thoai} onChange={(e) => setForm({ ...form, so_dien_thoai: e.target.value })} />
          <Input label="Email" type="email" value={form.email} onChange={(e) => setForm({ ...form, email: e.target.value })} />
          <Input label="TK oj.codedream" value={form.tai_khoan_oj} onChange={(e) => setForm({ ...form, tai_khoan_oj: e.target.value })} />
        </div>
        <div className="grid grid-cols-2 gap-3">
          <Select label="Giới tính" value={form.gioi_tinh} onChange={(e) => setForm({ ...form, gioi_tinh: e.target.value })}>
            <option value="">—</option>
            <option value="nam">Nam</option>
            <option value="nu">Nữ</option>
          </Select>
          <Input label="Ngày sinh" type="date" value={form.ngay_sinh} onChange={(e) => setForm({ ...form, ngay_sinh: e.target.value })} />
        </div>

        <div className="rounded-lg bg-slate-50 p-3">
          <div className="mb-2 text-sm font-semibold text-slate-600">Thông tin phụ huynh</div>
          <div className="grid grid-cols-2 gap-3">
            <Input label="Họ tên bố" value={form.bo_ho_ten} onChange={(e) => setForm({ ...form, bo_ho_ten: e.target.value })} />
            <Input label="SĐT bố" value={form.bo_sdt} onChange={(e) => setForm({ ...form, bo_sdt: e.target.value })} />
            <Input label="Họ tên mẹ" value={form.me_ho_ten} onChange={(e) => setForm({ ...form, me_ho_ten: e.target.value })} />
            <Input label="SĐT mẹ" value={form.me_sdt} onChange={(e) => setForm({ ...form, me_sdt: e.target.value })} />
          </div>
        </div>
        {loi && <p className="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-600">{loi}</p>}
      </div>
    </Modal>
  );
}
