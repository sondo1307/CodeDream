"use client";

import { useCallback, useEffect, useState } from "react";
import { useParams } from "next/navigation";
import Link from "next/link";
import { api } from "@/lib/api";
import { HocVien } from "@/lib/types";
import { Card, Badge, Spinner } from "@/components/ui";
import { Table, Th, Td, Tr } from "@/components/Table";
import { dinhDangNgay, nhan } from "@/lib/format";

interface ChuyenCan {
  tong_buoi: number;
  co_mat: number;
  vang: number;
  tre: number;
  co_phep: number;
  ty_le_chuyen_can: number;
}

export default function HocVienChiTiet() {
  const { id } = useParams<{ id: string }>();
  const [hv, setHv] = useState<HocVien | null>(null);
  const [cc, setCc] = useState<ChuyenCan | null>(null);
  const [loading, setLoading] = useState(true);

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

  return (
    <div>
      <Link href="/hoc-vien" className="text-sm text-brand hover:underline">← Danh sách học viên</Link>
      <div className="mb-5 mt-2 flex items-center gap-3">
        <h1 className="text-xl font-bold text-slate-800">{hv.ho_ten}</h1>
        <Badge tt={hv.trang_thai} />
      </div>

      <div className="grid grid-cols-1 gap-4 lg:grid-cols-3">
        <Card>
          <h3 className="mb-3 font-semibold text-slate-700">Thông tin</h3>
          <dl className="space-y-2 text-sm">
            <Row k="Ngày sinh" v={dinhDangNgay(hv.ngay_sinh)} />
            <Row k="Giới tính" v={hv.gioi_tinh === "nam" ? "Nam" : hv.gioi_tinh === "nu" ? "Nữ" : "—"} />
            <Row k="Trường" v={hv.truong || "—"} />
            <Row k="Điện thoại" v={hv.so_dien_thoai || "—"} />
            <Row k="Ghi chú" v={hv.ghi_chu || "—"} />
          </dl>
        </Card>

        <Card>
          <h3 className="mb-3 font-semibold text-slate-700">Chuyên cần</h3>
          {cc && cc.tong_buoi > 0 ? (
            <div>
              <div className="mb-2 text-3xl font-bold text-brand">{cc.ty_le_chuyen_can.toFixed(0)}%</div>
              <div className="space-y-1 text-sm text-slate-600">
                <div>Tổng buổi: {cc.tong_buoi}</div>
                <div>Có mặt: {cc.co_mat} · Trễ: {cc.tre}</div>
                <div>Vắng: {cc.vang} · Có phép: {cc.co_phep}</div>
              </div>
            </div>
          ) : (
            <p className="text-sm text-slate-400">Chưa có dữ liệu điểm danh.</p>
          )}
        </Card>

        <Card>
          <h3 className="mb-3 font-semibold text-slate-700">Phụ huynh</h3>
          {hv.phu_huynhs && hv.phu_huynhs.length > 0 ? (
            <ul className="space-y-2 text-sm">
              {hv.phu_huynhs.map((p) => (
                <li key={p.id} className="text-slate-700">
                  <span className="font-medium">{p.ho_ten}</span>
                  <span className="text-slate-400"> · {p.quan_he || "PH"} · {p.so_dien_thoai}</span>
                </li>
              ))}
            </ul>
          ) : (
            <p className="text-sm text-slate-400">Chưa liên kết phụ huynh.</p>
          )}
        </Card>
      </div>

      <div className="mt-6">
        <h3 className="mb-3 font-semibold text-slate-700">Lịch sử học tập</h3>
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
    </div>
  );
}

function Row({ k, v }: { k: string; v: string }) {
  return (
    <div className="flex justify-between gap-4">
      <dt className="text-slate-400">{k}</dt>
      <dd className="text-right font-medium text-slate-700">{v}</dd>
    </div>
  );
}
