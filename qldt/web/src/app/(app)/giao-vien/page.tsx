"use client";

import { useEffect, useState } from "react";
import { api } from "@/lib/api";
import { Card, Spinner, EmptyState, Badge } from "@/components/ui";
import { Table, Th, Td, Tr } from "@/components/Table";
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

  useEffect(() => {
    api.get<GiaoVien[]>("/giao-vien").then((r) => setDs(r.data ?? [])).finally(() => setLoading(false));
  }, []);

  const roles = (user?.vai_tros || []).map((v) => v.ma);
  const xemLuong = roles.includes("admin") || roles.includes("le_tan_ke_toan");

  return (
    <div>
      <h1 className="mb-1 text-xl font-bold text-slate-800">Thông tin giáo viên</h1>
      <p className="mb-4 text-sm text-slate-500">Danh sách giáo viên và số lớp đang phụ trách.</p>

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
              {xemLuong && <Th className="text-right">Đơn giá/buổi</Th>}
              <Th>Trạng thái</Th>
            </tr>
          }
        >
          {ds.map((g) => (
            <Tr key={g.id}>
              <Td className="font-medium text-slate-800">{g.ho_ten}</Td>
              <Td>{g.so_dien_thoai || "—"}</Td>
              <Td>{g.email || "—"}</Td>
              <Td className="text-right">{g.so_lop_dang_day}</Td>
              {xemLuong && <Td className="text-right">{dinhDangTien(g.luong_moi_buoi)}</Td>}
              <Td><Badge tt={g.trang_thai} /></Td>
            </Tr>
          ))}
        </Table>
      )}
    </div>
  );
}
