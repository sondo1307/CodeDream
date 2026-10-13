"use client";

import { useCallback, useEffect, useState } from "react";
import { useParams } from "next/navigation";
import { api, qs } from "@/lib/api";
import { LopHoc, BuoiHoc, GhiDanh, HocVien, DiemDanh } from "@/lib/types";
import { Button, Badge, Card, Spinner, Select, EmptyState } from "@/components/ui";
import { Table, Th, Td, Tr } from "@/components/Table";
import { Modal } from "@/components/Modal";
import { dinhDangNgayGio, tenThu, nhan } from "@/lib/format";

export default function LopHocChiTiet() {
  const { id } = useParams<{ id: string }>();
  const [lop, setLop] = useState<LopHoc | null>(null);
  const [buois, setBuois] = useState<BuoiHoc[]>([]);
  const [ghiDanhs, setGhiDanhs] = useState<GhiDanh[]>([]);
  const [tab, setTab] = useState<"buoi" | "hv">("buoi");
  const [loading, setLoading] = useState(true);
  const [moGhiDanh, setMoGhiDanh] = useState(false);
  const [diemDanhBuoi, setDiemDanhBuoi] = useState<BuoiHoc | null>(null);
  const [thongBao, setThongBao] = useState("");

  const tai = useCallback(() => {
    setLoading(true);
    Promise.all([
      api.get<LopHoc>(`/lop-hoc/${id}`),
      api.get<BuoiHoc[]>(`/lop-hoc/${id}/buoi-hoc`),
      api.get<GhiDanh[]>(`/lop-hoc/${id}/ghi-danh`),
    ])
      .then(([l, b, g]) => {
        setLop(l.data ?? null);
        setBuois(b.data ?? []);
        setGhiDanhs(g.data ?? []);
      })
      .finally(() => setLoading(false));
  }, [id]);
  useEffect(() => tai(), [tai]);

  async function sinhLich() {
    setThongBao("");
    try {
      const r = await api.post<{ so_buoi_tao: number; trung: unknown[] }>(`/lop-hoc/${id}/sinh-lich`, { xoa_buoi_cu: true });
      const so = r.data?.so_buoi_tao ?? 0;
      const trung = r.data?.trung?.length ?? 0;
      setThongBao(`Đã sinh ${so} buổi.` + (trung ? ` ${trung} buổi bị bỏ do trùng GV/phòng.` : ""));
      tai();
    } catch (e) {
      setThongBao(e instanceof Error ? e.message : "Lỗi sinh lịch");
    }
  }

  if (loading) return <Spinner />;
  if (!lop) return <p className="text-slate-500">Không tìm thấy lớp.</p>;

  return (
    <div>
      <div className="mb-5 flex flex-wrap items-start justify-between gap-3">
        <div>
          <h1 className="text-xl font-bold text-slate-800">{lop.ten}</h1>
          <p className="text-sm text-slate-500">
            {lop.khoa_hoc?.ten} · GV: {lop.giao_vien?.ho_ten || "chưa gán"} · Phòng {lop.phong || "—"} · <Badge tt={lop.trang_thai} />
          </p>
          <p className="mt-1 text-xs text-slate-400">
            Lịch: {(lop.lich || []).map((k) => `${tenThu(k.thu)} ${k.gio_bat_dau}-${k.gio_ket_thuc}`).join(", ") || "chưa có"}
          </p>
        </div>
        <Button onClick={sinhLich}>⟳ Sinh lịch buổi học</Button>
      </div>

      {thongBao && <p className="mb-4 rounded-lg bg-blue-50 px-3 py-2 text-sm text-blue-700">{thongBao}</p>}

      <div className="mb-4 flex gap-2 border-b border-slate-200">
        <button onClick={() => setTab("buoi")} className={`px-4 py-2 text-sm font-medium ${tab === "buoi" ? "border-b-2 border-brand text-brand" : "text-slate-500"}`}>
          Buổi học ({buois.length})
        </button>
        <button onClick={() => setTab("hv")} className={`px-4 py-2 text-sm font-medium ${tab === "hv" ? "border-b-2 border-brand text-brand" : "text-slate-500"}`}>
          Học viên ({ghiDanhs.length})
        </button>
      </div>

      {tab === "buoi" ? (
        buois.length === 0 ? (
          <EmptyState>Chưa có buổi học. Bấm &quot;Sinh lịch buổi học&quot; để tạo theo lịch lặp.</EmptyState>
        ) : (
          <Table head={<tr><Th>Thời gian</Th><Th>Phòng</Th><Th>Nội dung</Th><Th>Trạng thái</Th><Th></Th></tr>}>
            {buois.map((b) => (
              <Tr key={b.id}>
                <Td className="font-medium text-slate-800">{dinhDangNgayGio(b.ngay_gio)}</Td>
                <Td>{b.phong || "—"}</Td>
                <Td className="max-w-xs truncate">{b.noi_dung || "—"}</Td>
                <Td><Badge tt={b.trang_thai} /></Td>
                <Td className="text-right">
                  <Button variant="secondary" onClick={() => setDiemDanhBuoi(b)}>Điểm danh</Button>
                </Td>
              </Tr>
            ))}
          </Table>
        )
      ) : (
        <div>
          <div className="mb-3 flex justify-end">
            <Button onClick={() => setMoGhiDanh(true)}>+ Ghi danh học viên</Button>
          </div>
          {ghiDanhs.length === 0 ? (
            <EmptyState>Chưa có học viên trong lớp.</EmptyState>
          ) : (
            <Table head={<tr><Th>Học viên</Th><Th>Ngày ghi danh</Th><Th>Trạng thái</Th></tr>}>
              {ghiDanhs.map((g) => (
                <Tr key={g.id}>
                  <Td className="font-medium text-slate-800">{g.hoc_vien?.ho_ten}</Td>
                  <Td>{dinhDangNgayGio(g.ngay_ghi_danh)}</Td>
                  <Td><Badge tt={g.trang_thai} /></Td>
                </Tr>
              ))}
            </Table>
          )}
        </div>
      )}

      {moGhiDanh && <GhiDanhModal lopId={id} dangCo={ghiDanhs} onClose={() => setMoGhiDanh(false)} onDone={tai} />}
      {diemDanhBuoi && <DiemDanhModal buoi={diemDanhBuoi} ghiDanhs={ghiDanhs} onClose={() => setDiemDanhBuoi(null)} onDone={tai} />}
    </div>
  );
}

function GhiDanhModal({ lopId, dangCo, onClose, onDone }: { lopId: string; dangCo: GhiDanh[]; onClose: () => void; onDone: () => void }) {
  const [hvs, setHvs] = useState<HocVien[]>([]);
  const [chon, setChon] = useState("");
  const [loi, setLoi] = useState("");
  const daCoIds = new Set(dangCo.map((g) => g.hoc_vien_id));

  useEffect(() => {
    api.get<HocVien[]>("/hoc-vien" + qs({ kich_thuoc: 200 })).then((r) => setHvs((r.data ?? []).filter((h) => !daCoIds.has(h.id))));
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  async function submit() {
    setLoi("");
    try {
      await api.post("/ghi-danh", { hoc_vien_id: chon, lop_hoc_id: lopId });
      onClose();
      onDone();
    } catch (e) {
      setLoi(e instanceof Error ? e.message : "Lỗi");
    }
  }

  return (
    <Modal open onClose={onClose} title="Ghi danh học viên" footer={<><Button variant="secondary" onClick={onClose}>Hủy</Button><Button onClick={submit} disabled={!chon}>Ghi danh</Button></>}>
      <Select label="Chọn học viên" value={chon} onChange={(e) => setChon(e.target.value)}>
        <option value="">— Chọn —</option>
        {hvs.map((h) => (
          <option key={h.id} value={h.id}>{h.ho_ten}{h.so_dien_thoai ? ` (${h.so_dien_thoai})` : ""}</option>
        ))}
      </Select>
      {loi && <p className="mt-3 rounded-lg bg-red-50 px-3 py-2 text-sm text-red-600">{loi}</p>}
    </Modal>
  );
}

function DiemDanhModal({ buoi, ghiDanhs, onClose, onDone }: { buoi: BuoiHoc; ghiDanhs: GhiDanh[]; onClose: () => void; onDone: () => void }) {
  const [trangThai, setTrangThai] = useState<Record<string, string>>({});
  const [noiDung, setNoiDung] = useState(buoi.noi_dung || "");
  const [loi, setLoi] = useState("");
  const [luu, setLuu] = useState(false);
  const hocSinhs = ghiDanhs.filter((g) => g.trang_thai === "dang_hoc" || g.trang_thai === "bao_luu");

  useEffect(() => {
    api.get<DiemDanh[]>(`/buoi-hoc/${buoi.id}/diem-danh`).then((r) => {
      const m: Record<string, string> = {};
      (r.data ?? []).forEach((d) => (m[d.hoc_vien_id] = d.trang_thai));
      setTrangThai(m);
    });
  }, [buoi.id]);

  async function submit() {
    setLoi("");
    setLuu(true);
    try {
      const items = hocSinhs.map((g) => ({ hoc_vien_id: g.hoc_vien_id, trang_thai: trangThai[g.hoc_vien_id] || "co_mat" }));
      await api.post(`/buoi-hoc/${buoi.id}/diem-danh`, { items, noi_dung: noiDung });
      onClose();
      onDone();
    } catch (e) {
      setLoi(e instanceof Error ? e.message : "Lỗi");
    } finally {
      setLuu(false);
    }
  }

  const TRANG = ["co_mat", "tre", "vang", "co_phep"];

  return (
    <Modal
      open
      onClose={onClose}
      title={`Điểm danh — ${dinhDangNgayGio(buoi.ngay_gio)}`}
      footer={<><Button variant="secondary" onClick={onClose}>Hủy</Button><Button onClick={submit} disabled={luu}>{luu ? "Đang lưu..." : "Lưu điểm danh"}</Button></>}
    >
      {hocSinhs.length === 0 ? (
        <EmptyState>Lớp chưa có học viên đang học.</EmptyState>
      ) : (
        <div className="space-y-3">
          {hocSinhs.map((g) => (
            <div key={g.id} className="flex items-center justify-between gap-2 rounded-lg border border-slate-200 px-3 py-2">
              <span className="text-sm font-medium text-slate-700">{g.hoc_vien?.ho_ten}</span>
              <div className="flex gap-1">
                {TRANG.map((t) => (
                  <button
                    key={t}
                    onClick={() => setTrangThai({ ...trangThai, [g.hoc_vien_id]: t })}
                    className={`rounded-md px-2 py-1 text-xs font-medium ${
                      (trangThai[g.hoc_vien_id] || "co_mat") === t ? "bg-brand text-white" : "bg-slate-100 text-slate-600"
                    }`}
                  >
                    {nhan(t)}
                  </button>
                ))}
              </div>
            </div>
          ))}
          <label className="block">
            <span className="mb-1 block text-sm font-medium text-slate-700">Nội dung đã dạy</span>
            <textarea className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm" rows={2} value={noiDung} onChange={(e) => setNoiDung(e.target.value)} />
          </label>
          <p className="text-xs text-slate-400">Học viên vắng sẽ tự động gửi thông báo cho phụ huynh.</p>
        </div>
      )}
      {loi && <p className="mt-3 rounded-lg bg-red-50 px-3 py-2 text-sm text-red-600">{loi}</p>}
    </Modal>
  );
}
