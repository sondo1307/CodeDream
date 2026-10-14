"use client";

import { useCallback, useEffect, useState } from "react";
import { useParams } from "next/navigation";
import { api, qs } from "@/lib/api";
import { LopHoc, BuoiHoc, GhiDanh, HocVien, DiemDanh, KhungLich, NguoiDung } from "@/lib/types";
import { Button, Badge, Card, Spinner, Select, Input, EmptyState } from "@/components/ui";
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
  const [moSua, setMoSua] = useState(false);
  const [diemDanhBuoi, setDiemDanhBuoi] = useState<BuoiHoc | null>(null);
  const [suaBuoi, setSuaBuoi] = useState<BuoiHoc | null>(null);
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
            {lop.khoa_hoc?.ten} · GV: {lop.giao_vien?.ho_ten || "chưa gán"} · QL: {lop.quan_ly?.ho_ten || "chưa gán"} ·{" "}
            {lop.hinh_thuc === "online" ? (
              <>Online{lop.link_hoc ? <> · <a href={lop.link_hoc} target="_blank" rel="noreferrer" className="text-brand hover:underline">Link học ↗</a></> : ""}</>
            ) : (
              <>Phòng {lop.phong || "—"}</>
            )}{" "}
            · <Badge tt={lop.trang_thai} />
          </p>
          <p className="mt-1 text-xs text-slate-400">
            Lịch: {(lop.lich || []).map((k) => `${tenThu(k.thu)} ${k.gio_bat_dau}-${k.gio_ket_thuc}`).join(", ") || "chưa có"}
          </p>
        </div>
        <div className="flex gap-2">
          <Button variant="secondary" onClick={() => setMoSua(true)}>✎ Sửa lớp</Button>
          <Button onClick={sinhLich}>⟳ Sinh lịch buổi học</Button>
        </div>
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
          <Table head={<tr><Th>Thời gian</Th><Th>Phòng</Th><Th>Giáo viên</Th><Th>Nội dung</Th><Th>Trạng thái</Th><Th></Th></tr>}>
            {buois.map((b) => (
              <Tr key={b.id}>
                <Td className="font-medium text-slate-800">{dinhDangNgayGio(b.ngay_gio)}</Td>
                <Td>{b.phong || "—"}</Td>
                <Td>
                  {b.giao_vien_thay ? (
                    <span className="text-orange-600">
                      {b.giao_vien_thay.ho_ten} <span className="text-[10px]">(dạy thay)</span>
                    </span>
                  ) : (
                    lop.giao_vien?.ho_ten || "—"
                  )}
                </Td>
                <Td className="max-w-xs truncate">{b.noi_dung || "—"}</Td>
                <Td><Badge tt={b.trang_thai} /></Td>
                <Td className="text-right">
                  <div className="flex justify-end gap-2">
                    <Button variant="secondary" onClick={() => setSuaBuoi(b)}>Sửa</Button>
                    <Button variant="secondary" onClick={() => setDiemDanhBuoi(b)}>Điểm danh</Button>
                  </div>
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
      {moSua && <SuaLopModal lop={lop} onClose={() => setMoSua(false)} onDone={tai} />}
      {suaBuoi && <SuaBuoiModal buoi={suaBuoi} gvMacDinh={lop.giao_vien?.ho_ten} onClose={() => setSuaBuoi(null)} onDone={tai} />}
    </div>
  );
}

function SuaBuoiModal({ buoi, gvMacDinh, onClose, onDone }: { buoi: BuoiHoc; gvMacDinh?: string; onClose: () => void; onDone: () => void }) {
  const [gvs, setGvs] = useState<NguoiDung[]>([]);
  // input datetime-local cần định dạng "YYYY-MM-DDTHH:mm" theo giờ địa phương.
  const toLocal = (iso: string) => {
    const d = new Date(iso);
    const p = (n: number) => String(n).padStart(2, "0");
    return `${d.getFullYear()}-${p(d.getMonth() + 1)}-${p(d.getDate())}T${p(d.getHours())}:${p(d.getMinutes())}`;
  };
  const [f, setF] = useState({
    ngay_gio: toLocal(buoi.ngay_gio),
    phong: buoi.phong || "",
    trang_thai: buoi.trang_thai,
    noi_dung: buoi.noi_dung || "",
    giao_vien_thay_id: buoi.giao_vien_thay_id || "",
  });
  const [loi, setLoi] = useState("");
  const [luu, setLuu] = useState(false);

  useEffect(() => {
    api.get<NguoiDung[]>("/auth/nhan-vien?vai_tro=giao_vien").then((r) => setGvs(r.data ?? []));
  }, []);

  async function submit() {
    setLoi("");
    setLuu(true);
    try {
      await api.put(`/buoi-hoc/${buoi.id}`, {
        ngay_gio: f.ngay_gio ? new Date(f.ngay_gio).toISOString() : null,
        phong: f.phong,
        trang_thai: f.trang_thai,
        noi_dung: f.noi_dung,
        giao_vien_thay_id: f.giao_vien_thay_id,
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
      title="Sửa buổi học"
      footer={
        <>
          <Button variant="secondary" onClick={onClose}>Hủy</Button>
          <Button onClick={submit} disabled={luu}>{luu ? "Đang lưu..." : "Lưu"}</Button>
        </>
      }
    >
      <div className="space-y-3">
        <div className="grid grid-cols-2 gap-3">
          <Input label="Ngày giờ" type="datetime-local" value={f.ngay_gio} onChange={(e) => setF({ ...f, ngay_gio: e.target.value })} />
          <Input label="Phòng" value={f.phong} onChange={(e) => setF({ ...f, phong: e.target.value })} />
        </div>
        <Select label="Trạng thái" value={f.trang_thai} onChange={(e) => setF({ ...f, trang_thai: e.target.value })}>
          <option value="theo_ke_hoach">Theo kế hoạch</option>
          <option value="da_day">Đã dạy</option>
          <option value="day_bu">Dạy bù</option>
          <option value="huy">Hủy</option>
        </Select>
        <Select label="Giáo viên dạy thay (buổi này)" value={f.giao_vien_thay_id} onChange={(e) => setF({ ...f, giao_vien_thay_id: e.target.value })}>
          <option value="">— GV mặc định của lớp{gvMacDinh ? `: ${gvMacDinh}` : ""} —</option>
          {gvs.map((g) => (
            <option key={g.id} value={g.id}>{g.ho_ten}</option>
          ))}
        </Select>
        <label className="block">
          <span className="mb-1 block text-sm font-medium text-slate-700">Nội dung buổi học</span>
          <textarea className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm" rows={2} value={f.noi_dung} onChange={(e) => setF({ ...f, noi_dung: e.target.value })} />
        </label>
        {loi && <p className="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-600">{loi}</p>}
      </div>
    </Modal>
  );
}

function SuaLopModal({ lop, onClose, onDone }: { lop: LopHoc; onClose: () => void; onDone: () => void }) {
  const [gvs, setGvs] = useState<NguoiDung[]>([]);
  const [qls, setQls] = useState<NguoiDung[]>([]);
  const [f, setF] = useState({
    ten: lop.ten,
    giao_vien_id: lop.giao_vien_id || "",
    quan_ly_id: lop.quan_ly_id || "",
    hinh_thuc: lop.hinh_thuc || "offline",
    phong: lop.phong || "",
    link_hoc: lop.link_hoc || "",
    si_so_toi_da: lop.si_so_toi_da,
    trang_thai: lop.trang_thai,
    ngay_bat_dau: lop.ngay_bat_dau ? lop.ngay_bat_dau.slice(0, 10) : "",
    ngay_ket_thuc: lop.ngay_ket_thuc ? lop.ngay_ket_thuc.slice(0, 10) : "",
  });
  const [lich, setLich] = useState<KhungLich[]>(lop.lich && lop.lich.length ? lop.lich : [{ thu: 1, gio_bat_dau: "18:00", gio_ket_thuc: "19:30" }]);
  const [loi, setLoi] = useState("");
  const [luu, setLuu] = useState(false);

  useEffect(() => {
    api.get<NguoiDung[]>("/auth/nhan-vien?vai_tro=giao_vien").then((r) => setGvs(r.data ?? []));
    api.get<NguoiDung[]>("/auth/nhan-vien?vai_tro=quan_ly").then((r) => setQls(r.data ?? []));
  }, []);

  function doiKhung(i: number, patch: Partial<KhungLich>) {
    setLich((prev) => prev.map((k, idx) => (idx === i ? { ...k, ...patch } : k)));
  }

  async function submit() {
    setLoi("");
    setLuu(true);
    try {
      await api.put(`/lop-hoc/${lop.id}`, {
        ten: f.ten,
        giao_vien_id: f.giao_vien_id,
        quan_ly_id: f.quan_ly_id,
        hinh_thuc: f.hinh_thuc,
        phong: f.phong,
        link_hoc: f.link_hoc,
        si_so_toi_da: Number(f.si_so_toi_da),
        trang_thai: f.trang_thai,
        ngay_bat_dau: f.ngay_bat_dau ? new Date(f.ngay_bat_dau).toISOString() : null,
        ngay_ket_thuc: f.ngay_ket_thuc ? new Date(f.ngay_ket_thuc).toISOString() : null,
        lich,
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
      title="Sửa thông tin lớp học"
      size="lg"
      footer={
        <>
          <Button variant="secondary" onClick={onClose}>Hủy</Button>
          <Button onClick={submit} disabled={luu || !f.ten}>{luu ? "Đang lưu..." : "Lưu"}</Button>
        </>
      }
    >
      <div className="space-y-3">
        <Input label="Tên lớp *" value={f.ten} onChange={(e) => setF({ ...f, ten: e.target.value })} />
        <div className="grid grid-cols-2 gap-3">
          <Select label="Giáo viên dạy" value={f.giao_vien_id} onChange={(e) => setF({ ...f, giao_vien_id: e.target.value })}>
            <option value="">— Chưa gán —</option>
            {gvs.map((g) => (<option key={g.id} value={g.id}>{g.ho_ten}</option>))}
          </Select>
          <Select label="Quản lý lớp" value={f.quan_ly_id} onChange={(e) => setF({ ...f, quan_ly_id: e.target.value })}>
            <option value="">— Chưa gán —</option>
            {qls.map((q) => (<option key={q.id} value={q.id}>{q.ho_ten}</option>))}
          </Select>
        </div>
        <div className="grid grid-cols-2 gap-3">
          <Select label="Hình thức học" value={f.hinh_thuc} onChange={(e) => setF({ ...f, hinh_thuc: e.target.value })}>
            <option value="offline">Offline (tại trung tâm)</option>
            <option value="online">Online</option>
          </Select>
          {f.hinh_thuc === "online" ? (
            <Input label="Link học" value={f.link_hoc} onChange={(e) => setF({ ...f, link_hoc: e.target.value })} placeholder="https://meet.google.com/..." />
          ) : (
            <Input label="Phòng học" value={f.phong} onChange={(e) => setF({ ...f, phong: e.target.value })} />
          )}
        </div>
        <div className="grid grid-cols-2 gap-3">
          <Input label="Sĩ số tối đa" type="number" value={f.si_so_toi_da} onChange={(e) => setF({ ...f, si_so_toi_da: Number(e.target.value) })} />
          <Select label="Trạng thái" value={f.trang_thai} onChange={(e) => setF({ ...f, trang_thai: e.target.value })}>
            <option value="sap_mo">Sắp mở</option>
            <option value="dang_hoc">Đang học</option>
            <option value="hoan_thanh">Hoàn thành</option>
            <option value="tam_dung">Tạm dừng</option>
          </Select>
        </div>
        <div className="grid grid-cols-2 gap-3">
          <Input label="Ngày bắt đầu" type="date" value={f.ngay_bat_dau} onChange={(e) => setF({ ...f, ngay_bat_dau: e.target.value })} />
          <Input label="Ngày kết thúc" type="date" value={f.ngay_ket_thuc} onChange={(e) => setF({ ...f, ngay_ket_thuc: e.target.value })} />
        </div>

        <div>
          <div className="mb-1 flex items-center justify-between">
            <span className="text-sm font-medium text-slate-700">Lịch lặp theo tuần</span>
            <button type="button" className="text-sm text-brand hover:underline" onClick={() => setLich([...lich, { thu: 1, gio_bat_dau: "18:00", gio_ket_thuc: "19:30" }])}>
              + Thêm khung
            </button>
          </div>
          <div className="space-y-2">
            {lich.map((k, i) => (
              <div key={i} className="flex items-center gap-2">
                <select className="rounded-lg border border-slate-300 px-2 py-1.5 text-sm" value={k.thu} onChange={(e) => doiKhung(i, { thu: Number(e.target.value) })}>
                  {[1, 2, 3, 4, 5, 6, 7].map((t) => (<option key={t} value={t}>{tenThu(t)}</option>))}
                </select>
                <input type="time" className="rounded-lg border border-slate-300 px-2 py-1.5 text-sm" value={k.gio_bat_dau} onChange={(e) => doiKhung(i, { gio_bat_dau: e.target.value })} />
                <span className="text-slate-400">→</span>
                <input type="time" className="rounded-lg border border-slate-300 px-2 py-1.5 text-sm" value={k.gio_ket_thuc} onChange={(e) => doiKhung(i, { gio_ket_thuc: e.target.value })} />
                {lich.length > 1 && (
                  <button type="button" className="text-red-500 hover:text-red-700" onClick={() => setLich(lich.filter((_, idx) => idx !== i))}>✕</button>
                )}
              </div>
            ))}
          </div>
          <p className="mt-1 text-xs text-slate-400">Sau khi đổi lịch, bấm &quot;Sinh lịch buổi học&quot; để tạo lại buổi theo lịch mới.</p>
        </div>
        {loi && <p className="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-600">{loi}</p>}
      </div>
    </Modal>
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
