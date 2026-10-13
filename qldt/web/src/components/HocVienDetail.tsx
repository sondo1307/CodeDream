"use client";

import { useCallback, useEffect, useState } from "react";
import { api } from "@/lib/api";
import { HocVien } from "@/lib/types";
import { Card, Badge, Spinner, Button, Input, Select } from "@/components/ui";
import { Modal } from "@/components/Modal";
import { Table, Th, Td, Tr } from "@/components/Table";
import { dinhDangNgay, nhan } from "@/lib/format";
import { layBo, layMe } from "@/lib/hocvien";

interface ChuyenCan {
  tong_buoi: number;
  co_mat: number;
  vang: number;
  tre: number;
  co_phep: number;
  ty_le_chuyen_can: number;
}

// Nội dung chi tiết học viên — dùng trong popup (và có thể cả trang riêng).
export default function HocVienDetail({ id, onUpdated }: { id: string; onUpdated?: () => void }) {
  const [hv, setHv] = useState<HocVien | null>(null);
  const [cc, setCc] = useState<ChuyenCan | null>(null);
  const [loading, setLoading] = useState(true);
  const [moSua, setMoSua] = useState(false);

  const tai = useCallback(() => {
    setLoading(true);
    Promise.all([api.get<HocVien>(`/hoc-vien/${id}`), api.get<ChuyenCan>(`/hoc-vien/${id}/chuyen-can`)])
      .then(([h, c]) => {
        setHv(h.data ?? null);
        setCc(c.data ?? null);
      })
      .finally(() => setLoading(false));
  }, [id]);
  useEffect(() => tai(), [tai]);

  if (loading) return <Spinner />;
  if (!hv) return <p className="text-slate-500">Không tìm thấy học viên.</p>;

  const bo = layBo(hv);
  const me = layMe(hv);

  return (
    <div>
      <div className="mb-4 flex items-center justify-between gap-3">
        <div className="flex items-center gap-3">
          <h2 className="text-lg font-bold text-slate-800">{hv.ho_ten}</h2>
          <Badge tt={hv.trang_thai} />
        </div>
        <Button variant="secondary" onClick={() => setMoSua(true)}>✎ Sửa hồ sơ</Button>
      </div>

      <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
        <Card>
          <h3 className="mb-3 font-semibold text-slate-700">Thông tin học viên</h3>
          <dl className="space-y-2 text-sm">
            <Row k="Ngày sinh" v={dinhDangNgay(hv.ngay_sinh)} />
            <Row k="Giới tính" v={hv.gioi_tinh === "nam" ? "Nam" : hv.gioi_tinh === "nu" ? "Nữ" : "—"} />
            <Row k="Trường" v={hv.truong || "—"} />
            <Row k="SĐT học viên" v={hv.so_dien_thoai || "—"} />
            <Row k="Email" v={hv.email || "—"} />
            <Row k="TK oj.codedream" v={hv.tai_khoan_oj || "—"} />
            <Row k="Ghi chú" v={hv.ghi_chu || "—"} />
          </dl>
        </Card>

        <div className="space-y-4">
          <Card>
            <h3 className="mb-3 font-semibold text-slate-700">Phụ huynh</h3>
            <dl className="space-y-2 text-sm">
              <Row k="Bố" v={bo ? `${bo.ho_ten}${bo.so_dien_thoai ? " · " + bo.so_dien_thoai : ""}` : "—"} />
              <Row k="Mẹ" v={me ? `${me.ho_ten}${me.so_dien_thoai ? " · " + me.so_dien_thoai : ""}` : "—"} />
            </dl>
          </Card>

          <Card>
            <h3 className="mb-3 font-semibold text-slate-700">Chuyên cần</h3>
            {cc && cc.tong_buoi > 0 ? (
              <div>
                <div className="mb-1 text-2xl font-bold text-brand">{cc.ty_le_chuyen_can.toFixed(0)}%</div>
                <div className="text-sm text-slate-600">
                  {cc.tong_buoi} buổi · Có mặt {cc.co_mat} · Trễ {cc.tre} · Vắng {cc.vang} · Phép {cc.co_phep}
                </div>
              </div>
            ) : (
              <p className="text-sm text-slate-400">Chưa có dữ liệu điểm danh.</p>
            )}
          </Card>
        </div>
      </div>

      <div className="mt-4">
        <h3 className="mb-2 font-semibold text-slate-700">Lịch sử học tập</h3>
        {hv.ghi_danhs && hv.ghi_danhs.length > 0 ? (
          <Table head={<tr><Th>Lớp</Th><Th>Khóa</Th><Th>Ngày ghi danh</Th><Th>Trạng thái</Th></tr>}>
            {hv.ghi_danhs.map((g) => (
              <Tr key={g.id}>
                <Td className="font-medium text-slate-800">{g.lop_hoc?.ten || "—"}</Td>
                <Td>{g.lop_hoc?.khoa_hoc?.ten || "—"}</Td>
                <Td>{dinhDangNgay(g.ngay_ghi_danh)}</Td>
                <Td>{nhan(g.trang_thai)}</Td>
              </Tr>
            ))}
          </Table>
        ) : (
          <p className="text-sm text-slate-400">Chưa ghi danh lớp nào.</p>
        )}
      </div>

      {moSua && (
        <SuaHocVienModal
          hv={hv}
          onClose={() => setMoSua(false)}
          onDone={() => {
            tai();
            onUpdated?.();
          }}
        />
      )}
    </div>
  );
}

function Row({ k, v }: { k: string; v: string }) {
  return (
    <div className="flex justify-between gap-4">
      <dt className="shrink-0 text-slate-400">{k}</dt>
      <dd className="text-right font-medium text-slate-700">{v}</dd>
    </div>
  );
}

export function SuaHocVienModal({ hv, onClose, onDone }: { hv: HocVien; onClose: () => void; onDone: () => void }) {
  const bo = layBo(hv);
  const me = layMe(hv);
  const [f, setF] = useState({
    ho_ten: hv.ho_ten,
    truong: hv.truong || "",
    so_dien_thoai: hv.so_dien_thoai || "",
    email: hv.email || "",
    tai_khoan_oj: hv.tai_khoan_oj || "",
    gioi_tinh: hv.gioi_tinh || "",
    ngay_sinh: hv.ngay_sinh ? hv.ngay_sinh.slice(0, 10) : "",
    trang_thai: hv.trang_thai,
    bo_ho_ten: bo?.ho_ten || "",
    bo_sdt: bo?.so_dien_thoai || "",
    me_ho_ten: me?.ho_ten || "",
    me_sdt: me?.so_dien_thoai || "",
  });
  const [loi, setLoi] = useState("");
  const [luu, setLuu] = useState(false);

  async function submit() {
    setLoi("");
    setLuu(true);
    try {
      await api.put(`/hoc-vien/${hv.id}`, {
        ho_ten: f.ho_ten,
        truong: f.truong,
        so_dien_thoai: f.so_dien_thoai,
        email: f.email,
        tai_khoan_oj: f.tai_khoan_oj,
        gioi_tinh: f.gioi_tinh,
        trang_thai: f.trang_thai,
        ngay_sinh: f.ngay_sinh ? new Date(f.ngay_sinh).toISOString() : null,
        bo_ho_ten: f.bo_ho_ten,
        bo_sdt: f.bo_sdt,
        me_ho_ten: f.me_ho_ten,
        me_sdt: f.me_sdt,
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
      title="Sửa hồ sơ học viên"
      footer={
        <>
          <Button variant="secondary" onClick={onClose}>Hủy</Button>
          <Button onClick={submit} disabled={luu || !f.ho_ten}>{luu ? "Đang lưu..." : "Lưu"}</Button>
        </>
      }
    >
      <div className="space-y-3">
        <Input label="Họ tên học viên *" value={f.ho_ten} onChange={(e) => setF({ ...f, ho_ten: e.target.value })} />
        <div className="grid grid-cols-2 gap-3">
          <Input label="Trường" value={f.truong} onChange={(e) => setF({ ...f, truong: e.target.value })} />
          <Input label="SĐT học viên" value={f.so_dien_thoai} onChange={(e) => setF({ ...f, so_dien_thoai: e.target.value })} />
          <Input label="Email" type="email" value={f.email} onChange={(e) => setF({ ...f, email: e.target.value })} />
          <Input label="TK oj.codedream" value={f.tai_khoan_oj} onChange={(e) => setF({ ...f, tai_khoan_oj: e.target.value })} />
        </div>
        <div className="grid grid-cols-3 gap-3">
          <Select label="Giới tính" value={f.gioi_tinh} onChange={(e) => setF({ ...f, gioi_tinh: e.target.value })}>
            <option value="">—</option>
            <option value="nam">Nam</option>
            <option value="nu">Nữ</option>
          </Select>
          <Input label="Ngày sinh" type="date" value={f.ngay_sinh} onChange={(e) => setF({ ...f, ngay_sinh: e.target.value })} />
          <Select label="Trạng thái" value={f.trang_thai} onChange={(e) => setF({ ...f, trang_thai: e.target.value })}>
            <option value="tiem_nang">Tiềm năng</option>
            <option value="dang_hoc">Đang học</option>
            <option value="bao_luu">Bảo lưu</option>
            <option value="nghi">Nghỉ</option>
          </Select>
        </div>
        <div className="rounded-lg bg-slate-50 p-3">
          <div className="mb-2 text-sm font-semibold text-slate-600">Thông tin phụ huynh</div>
          <div className="grid grid-cols-2 gap-3">
            <Input label="Họ tên bố" value={f.bo_ho_ten} onChange={(e) => setF({ ...f, bo_ho_ten: e.target.value })} />
            <Input label="SĐT bố" value={f.bo_sdt} onChange={(e) => setF({ ...f, bo_sdt: e.target.value })} />
            <Input label="Họ tên mẹ" value={f.me_ho_ten} onChange={(e) => setF({ ...f, me_ho_ten: e.target.value })} />
            <Input label="SĐT mẹ" value={f.me_sdt} onChange={(e) => setF({ ...f, me_sdt: e.target.value })} />
          </div>
        </div>
        {loi && <p className="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-600">{loi}</p>}
      </div>
    </Modal>
  );
}
