"use client";

import { useCallback, useEffect, useState } from "react";
import { api, qs } from "@/lib/api";
import { Card, Button, Input, Spinner, EmptyState, Badge } from "@/components/ui";
import { dinhDangTien, dinhDangNgayGio } from "@/lib/format";

interface PhanHoi {
  id: string;
  thang: string;
  trang_thai: string; // da_xac_nhan | phan_hoi
  luong_tinh: number;
  so_luong: number;
  noi_dung: string;
  da_xem: boolean;
  created_at: string;
  nguoi_dung?: { ho_ten?: string; vai_tros?: { ma: string; ten: string }[] };
}

function thangNay(): string {
  const d = new Date();
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, "0")}`;
}

export default function PhanHoiLuongPage() {
  const [thang, setThang] = useState(thangNay());
  const [ds, setDs] = useState<PhanHoi[]>([]);
  const [chuaXem, setChuaXem] = useState(0);
  const [loading, setLoading] = useState(true);

  const tai = useCallback(() => {
    setLoading(true);
    api
      .get<{ ds: PhanHoi[]; chua_xem: number }>("/bao-cao/phan-hoi-luong" + qs({ thang }))
      .then((r) => {
        setDs(r.data?.ds ?? []);
        setChuaXem(r.data?.chua_xem ?? 0);
      })
      .finally(() => setLoading(false));
  }, [thang]);
  useEffect(() => tai(), [tai]);

  async function daXem(id: string) {
    await api.put(`/bao-cao/phan-hoi-luong/${id}/da-xem`);
    tai();
  }

  const phanHoi = ds.filter((x) => x.trang_thai === "phan_hoi");
  const xacNhan = ds.filter((x) => x.trang_thai === "da_xac_nhan");

  return (
    <div>
      <div className="mb-4 flex flex-wrap items-center justify-between gap-2">
        <div>
          <h1 className="text-xl font-bold text-slate-800">
            Phản hồi lương {chuaXem > 0 && <span className="ml-1 rounded-full bg-red-500 px-2 py-0.5 text-xs text-white">{chuaXem} mới</span>}
          </h1>
          <p className="text-sm text-slate-500">Nhân viên xác nhận / phản hồi sai bảng lương tháng.</p>
        </div>
        <Input type="month" value={thang} onChange={(e) => setThang(e.target.value)} className="w-40" />
      </div>

      {loading ? (
        <Spinner />
      ) : ds.length === 0 ? (
        <EmptyState>Chưa có xác nhận/phản hồi lương trong tháng này.</EmptyState>
      ) : (
        <>
          {phanHoi.length > 0 && (
            <div className="mb-5">
              <h3 className="mb-2 font-semibold text-red-600">Phản hồi cần xử lý ({phanHoi.length})</h3>
              <div className="space-y-3">
                {phanHoi.map((x) => (
                  <Card key={x.id} className={x.da_xem ? "opacity-70" : "border-amber-300"}>
                    <div className="flex items-start justify-between gap-3">
                      <div className="min-w-0">
                        <div className="flex items-center gap-2">
                          <span className="font-semibold text-slate-800">{x.nguoi_dung?.ho_ten || "—"}</span>
                          <span className="text-xs text-slate-400">
                            {x.nguoi_dung?.vai_tros?.map((v) => v.ten).join(", ")} · Tháng {x.thang}
                          </span>
                          {!x.da_xem && <Badge tt="moi" />}
                        </div>
                        <p className="mt-2 rounded-lg bg-amber-50 px-3 py-2 text-sm text-slate-700">{x.noi_dung}</p>
                        <div className="mt-2 text-xs text-slate-400">
                          Lương tính: {dinhDangTien(x.luong_tinh)} · {x.so_luong} đơn vị · {dinhDangNgayGio(x.created_at)}
                        </div>
                      </div>
                      {!x.da_xem && (
                        <Button variant="secondary" onClick={() => daXem(x.id)}>Đã xử lý</Button>
                      )}
                    </div>
                  </Card>
                ))}
              </div>
            </div>
          )}

          {xacNhan.length > 0 && (
            <div>
              <h3 className="mb-2 font-semibold text-slate-700">Đã xác nhận đúng ({xacNhan.length})</h3>
              <div className="space-y-2">
                {xacNhan.map((x) => (
                  <div key={x.id} className="flex items-center justify-between rounded-lg border border-slate-200 bg-white px-4 py-2 text-sm">
                    <span className="font-medium text-slate-800">{x.nguoi_dung?.ho_ten || "—"}</span>
                    <span className="text-slate-500">Tháng {x.thang} · {dinhDangTien(x.luong_tinh)}</span>
                    <span className="text-green-600">✓ Đã xác nhận</span>
                  </div>
                ))}
              </div>
            </div>
          )}
        </>
      )}
    </div>
  );
}
