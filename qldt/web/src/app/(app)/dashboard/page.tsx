"use client";

import { useEffect, useState } from "react";
import { api } from "@/lib/api";
import { TongQuan } from "@/lib/types";
import { Card, Spinner } from "@/components/ui";
import { dinhDangTien } from "@/lib/format";
import { useAuth } from "@/lib/auth";
import { useRouter } from "next/navigation";

function TheSoLieu({ nhan, giaTri, mau, phu }: { nhan: string; giaTri: string; mau: string; phu?: string }) {
  return (
    <Card>
      <div className="text-sm text-slate-500">{nhan}</div>
      <div className={`mt-2 text-2xl font-bold ${mau}`}>{giaTri}</div>
      {phu && <div className="mt-1 text-xs text-slate-400">{phu}</div>}
    </Card>
  );
}

export default function DashboardPage() {
  const { coQuyen, trangChinh } = useAuth();
  const router = useRouter();
  const [data, setData] = useState<TongQuan | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    // Giáo viên không có quyền xem báo cáo → chuyển về trang chủ phù hợp.
    if (!coQuyen("bao_cao", "view")) {
      router.replace(trangChinh());
      return;
    }
    api
      .get<TongQuan>("/bao-cao/tong-quan")
      .then((r) => setData(r.data ?? null))
      .finally(() => setLoading(false));
  }, [coQuyen, trangChinh, router]);

  if (loading) return <Spinner />;
  if (!data) return <p className="text-slate-500">Không tải được dữ liệu.</p>;

  return (
    <div>
      <h1 className="mb-1 text-xl font-bold text-slate-800">Tổng quan</h1>
      <p className="mb-6 text-sm text-slate-500">Bức tranh nhanh về hoạt động của trung tâm.</p>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <TheSoLieu nhan="Học viên đang học" giaTri={String(data.hoc_vien_dang_hoc)} mau="text-slate-800" phu={`Tổng ${data.tong_hoc_vien} hồ sơ`} />
        <TheSoLieu nhan="Lớp đang học" giaTri={String(data.lop_dang_hoc)} mau="text-slate-800" phu={`${data.buoi_hom_nay} buổi hôm nay`} />
        <TheSoLieu nhan="Doanh thu tháng này" giaTri={dinhDangTien(data.doanh_thu_thang)} mau="text-green-600" />
        <TheSoLieu nhan="Tổng công nợ" giaTri={dinhDangTien(data.tong_cong_no)} mau="text-red-600" phu="Học phí chưa thu" />
      </div>

      <div className="mt-4 grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <TheSoLieu nhan="Lead mới tháng này" giaTri={String(data.lead_moi_thang)} mau="text-slate-800" />
        <TheSoLieu nhan="Tỷ lệ chuyển đổi" giaTri={`${data.ty_le_chuyen_doi.toFixed(1)}%`} mau="text-brand" phu="Lead → học viên" />
      </div>
    </div>
  );
}
