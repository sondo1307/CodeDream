"use client";

import { useCallback, useEffect, useState } from "react";
import { api, qs } from "@/lib/api";
import { BuoiHoc, NguoiDung } from "@/lib/types";
import { Input, Select, Spinner, EmptyState, Badge } from "@/components/ui";
import { Table, Th, Td, Tr } from "@/components/Table";
import { dinhDangNgayGio } from "@/lib/format";

function dauTuan(): string {
  const d = new Date();
  const day = (d.getDay() + 6) % 7; // T2 = 0
  d.setDate(d.getDate() - day);
  d.setHours(0, 0, 0, 0);
  return d.toISOString().slice(0, 10);
}
function cuoiTuan(): string {
  const d = new Date(dauTuan());
  d.setDate(d.getDate() + 7);
  return d.toISOString().slice(0, 10);
}

export default function LichPage() {
  const [ds, setDs] = useState<BuoiHoc[]>([]);
  const [gvs, setGvs] = useState<NguoiDung[]>([]);
  const [gv, setGv] = useState("");
  const [tu, setTu] = useState(dauTuan());
  const [den, setDen] = useState(cuoiTuan());
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api.get<NguoiDung[]>("/auth/nhan-vien?vai_tro=giao_vien").then((r) => setGvs(r.data ?? []));
  }, []);

  const tai = useCallback(() => {
    setLoading(true);
    api
      .get<BuoiHoc[]>(
        "/buoi-hoc" +
          qs({
            giao_vien_id: gv,
            tu: tu ? new Date(tu).toISOString() : "",
            den: den ? new Date(den + "T23:59:59").toISOString() : "",
          }),
      )
      .then((r) => setDs(r.data ?? []))
      .finally(() => setLoading(false));
  }, [gv, tu, den]);
  useEffect(() => tai(), [tai]);

  return (
    <div>
      <h1 className="mb-1 text-xl font-bold text-slate-800">Lịch dạy</h1>
      <p className="mb-5 text-sm text-slate-500">Lịch tổng theo giáo viên / phòng / khoảng thời gian.</p>

      <div className="mb-4 flex flex-wrap gap-3">
        <Select value={gv} onChange={(e) => setGv(e.target.value)} className="w-52">
          <option value="">Tất cả giáo viên</option>
          {gvs.map((g) => (
            <option key={g.id} value={g.id}>{g.ho_ten}</option>
          ))}
        </Select>
        <Input type="date" value={tu} onChange={(e) => setTu(e.target.value)} className="w-40" />
        <Input type="date" value={den} onChange={(e) => setDen(e.target.value)} className="w-40" />
      </div>

      {loading ? (
        <Spinner />
      ) : ds.length === 0 ? (
        <EmptyState>Không có buổi học trong khoảng này.</EmptyState>
      ) : (
        <Table head={<tr><Th>Thời gian</Th><Th>Lớp</Th><Th>Giáo viên</Th><Th>Phòng</Th><Th>Trạng thái</Th></tr>}>
          {ds.map((b) => (
            <Tr key={b.id}>
              <Td className="font-medium text-slate-800">{dinhDangNgayGio(b.ngay_gio)}</Td>
              <Td>{b.lop_hoc?.ten || "—"}</Td>
              <Td>{b.lop_hoc?.giao_vien?.ho_ten || "—"}</Td>
              <Td>{b.phong || "—"}</Td>
              <Td><Badge tt={b.trang_thai} /></Td>
            </Tr>
          ))}
        </Table>
      )}
    </div>
  );
}
