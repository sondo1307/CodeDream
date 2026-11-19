"use client";

import { useCallback, useEffect, useState } from "react";
import { api, qs } from "@/lib/api";
import { Card, Input, Spinner, EmptyState, Badge } from "@/components/ui";
import { Table, Th, Td, Tr } from "@/components/Table";
import { dinhDangTien, dinhDangNgay, nhan } from "@/lib/format";
import LuongNhanVien from "@/components/finance/LuongNhanVien";
import BangCongNo from "@/components/finance/BangCongNo";

type Tab = "tong_quan" | "thu" | "chi" | "cong_no";

function thangNay(): string {
  const d = new Date();
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, "0")}`;
}

export default function TaiChinhPage() {
  const [tab, setTab] = useState<Tab>("tong_quan");

  return (
    <div>
      <h1 className="mb-1 text-xl font-bold text-slate-800">Chi &amp; Thu</h1>
      <p className="mb-4 text-sm text-slate-500">Báo cáo tài chính của trung tâm theo tháng.</p>

      <div className="mb-5 flex gap-1 overflow-x-auto border-b border-slate-200">
        {([
          ["tong_quan", "Tổng quan"],
          ["thu", "Thu"],
          ["chi", "Lương nhân viên"],
          ["cong_no", "Công nợ"],
        ] as [Tab, string][]).map(([k, label]) => (
          <button
            key={k}
            onClick={() => setTab(k)}
            className={`whitespace-nowrap px-4 py-2 text-sm font-medium ${
              tab === k ? "border-b-2 border-brand text-brand" : "text-slate-500"
            }`}
          >
            {label}
          </button>
        ))}
      </div>

      {tab === "tong_quan" && <TongQuan />}
      {tab === "thu" && <TabThu />}
      {tab === "chi" && <LuongNhanVien />}
      {tab === "cong_no" && <BangCongNo />}
    </div>
  );
}

interface TaiChinhThang {
  thang: string;
  tong_thu: number;
  tong_hoan: number;
  thuc_thu: number;
  tong_chi_luong: number;
  tong_chi: number;
  loi_nhuan: number;
  tong_cong_no: number;
  so_giao_dich: number;
  so_buoi_day: number;
}

function TongQuan() {
  const [thang, setThang] = useState(thangNay());
  const [d, setD] = useState<TaiChinhThang | null>(null);
  const [loading, setLoading] = useState(true);

  const tai = useCallback(() => {
    setLoading(true);
    api
      .get<TaiChinhThang>("/bao-cao/tai-chinh" + qs({ thang }))
      .then((r) => setD(r.data ?? null))
      .finally(() => setLoading(false));
  }, [thang]);
  useEffect(() => tai(), [tai]);

  return (
    <div>
      <div className="mb-4 flex items-center gap-2">
        <span className="text-sm text-slate-500">Tháng:</span>
        <Input type="month" value={thang} onChange={(e) => setThang(e.target.value)} className="w-40" />
      </div>

      {loading ? (
        <Spinner />
      ) : !d ? (
        <EmptyState>Không có dữ liệu.</EmptyState>
      ) : (
        <>
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
            <Card>
              <div className="text-sm text-slate-500">Thực thu trong tháng</div>
              <div className="mt-1 text-2xl font-bold text-green-600">{dinhDangTien(d.thuc_thu)}</div>
              <div className="mt-1 text-xs text-slate-400">{d.so_giao_dich} giao dịch</div>
            </Card>
            <Card>
              <div className="text-sm text-slate-500">Chi lương giáo viên</div>
              <div className="mt-1 text-2xl font-bold text-red-600">{dinhDangTien(d.tong_chi_luong)}</div>
              <div className="mt-1 text-xs text-slate-400">{d.so_buoi_day} buổi đã dạy</div>
            </Card>
            <Card>
              <div className="text-sm text-slate-500">Lợi nhuận ước tính</div>
              <div className={`mt-1 text-2xl font-bold ${d.loi_nhuan >= 0 ? "text-brand" : "text-red-600"}`}>
                {dinhDangTien(d.loi_nhuan)}
              </div>
              <div className="mt-1 text-xs text-slate-400">Thực thu − chi</div>
            </Card>
            <Card>
              <div className="text-sm text-slate-500">Công nợ phải thu</div>
              <div className="mt-1 text-2xl font-bold text-amber-600">{dinhDangTien(d.tong_cong_no)}</div>
              <div className="mt-1 text-xs text-slate-400">Học phí chưa thu</div>
            </Card>
          </div>

          <Card className="mt-4">
            <h3 className="mb-3 font-semibold text-slate-700">Chi tiết tháng {d.thang}</h3>
            <dl className="grid grid-cols-1 gap-x-8 gap-y-2 text-sm sm:grid-cols-2">
              <Dong k="Tổng thu (đã thanh toán)" v={dinhDangTien(d.tong_thu)} />
              <Dong k="Hoàn phí" v={dinhDangTien(d.tong_hoan)} do />
              <Dong k="Thực thu (ròng)" v={dinhDangTien(d.thuc_thu)} dam />
              <Dong k="Tổng chi (lương GV)" v={dinhDangTien(d.tong_chi)} do />
              <Dong k="Lợi nhuận ước tính" v={dinhDangTien(d.loi_nhuan)} dam />
              <Dong k="Công nợ phải thu" v={dinhDangTien(d.tong_cong_no)} />
            </dl>
          </Card>
        </>
      )}
    </div>
  );
}

function Dong({ k, v, do: amDo, dam }: { k: string; v: string; do?: boolean; dam?: boolean }) {
  return (
    <div className="flex justify-between gap-4 border-b border-slate-100 py-1">
      <dt className="text-slate-500">{k}</dt>
      <dd className={`font-medium ${amDo ? "text-red-600" : dam ? "font-bold text-slate-800" : "text-slate-700"}`}>{v}</dd>
    </div>
  );
}

interface GiaoDichThu {
  id: string;
  ngay: string;
  so_tien: number;
  phuong_thuc: string;
  trang_thai: string;
  ghi_danh?: { hoc_vien?: { ho_ten?: string }; lop_hoc?: { ten?: string } };
}

function TabThu() {
  const [thang, setThang] = useState(thangNay());
  const [ds, setDs] = useState<GiaoDichThu[]>([]);
  const [loading, setLoading] = useState(true);

  const tai = useCallback(() => {
    setLoading(true);
    api.get<GiaoDichThu[]>("/bao-cao/thu" + qs({ thang })).then((r) => setDs(r.data ?? [])).finally(() => setLoading(false));
  }, [thang]);
  useEffect(() => tai(), [tai]);

  const tong = ds.filter((t) => t.trang_thai === "da_thanh_toan").reduce((s, t) => s + t.so_tien, 0);
  const hoan = ds.filter((t) => t.trang_thai === "hoan").reduce((s, t) => s + t.so_tien, 0);

  return (
    <div>
      <div className="mb-4 flex flex-wrap items-center justify-between gap-2">
        <div className="flex items-center gap-2">
          <span className="text-sm text-slate-500">Tháng:</span>
          <Input type="month" value={thang} onChange={(e) => setThang(e.target.value)} className="w-40" />
        </div>
        <div className="text-sm text-slate-600">
          Thu: <span className="font-semibold text-green-600">{dinhDangTien(tong)}</span>
          {hoan > 0 && <> · Hoàn: <span className="font-semibold text-red-600">{dinhDangTien(hoan)}</span></>}
        </div>
      </div>

      {loading ? (
        <Spinner />
      ) : ds.length === 0 ? (
        <EmptyState>Không có giao dịch thu trong tháng này.</EmptyState>
      ) : (
        <Table head={<tr><Th>Ngày</Th><Th>Học viên</Th><Th>Lớp</Th><Th>Phương thức</Th><Th className="text-right">Số tiền</Th><Th>Trạng thái</Th></tr>}>
          {ds.map((t) => (
            <Tr key={t.id}>
              <Td>{dinhDangNgay(t.ngay)}</Td>
              <Td className="font-medium text-slate-800">{t.ghi_danh?.hoc_vien?.ho_ten || "—"}</Td>
              <Td>{t.ghi_danh?.lop_hoc?.ten || "—"}</Td>
              <Td>{nhan(t.phuong_thuc)}</Td>
              <Td className={`text-right font-semibold ${t.trang_thai === "hoan" ? "text-red-600" : "text-green-600"}`}>
                {t.trang_thai === "hoan" ? "−" : ""}{dinhDangTien(t.so_tien)}
              </Td>
              <Td><Badge tt={t.trang_thai} /></Td>
            </Tr>
          ))}
        </Table>
      )}
    </div>
  );
}
