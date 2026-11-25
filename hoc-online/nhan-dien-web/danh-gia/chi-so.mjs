// Số đánh giá giống nhan-dien/danh-gia/danh_gia.py (module thuần, dùng chung cho Node và trang thử).
// ds: [{tep: 'game/x.jpg', dung, ai, doTinCay, luat, doTre: {...}}]. "Báo oan" = nhãn chơi với doTinCay ≥ NGUONG_CHOI trên ảnh học / khác.
export const NGUONG_CHOI = 0.6;

export function phanVi(a, q) {
  const s = [...a].sort((x, y) => x - y);
  if (!s.length) return 0;
  // Python round() làm tròn nửa về số chẵn; giữ đúng để số trùng với danh_gia.py
  const v = q * (s.length - 1);
  let k = Math.round(v);
  if (Math.abs(v - Math.trunc(v) - 0.5) < 1e-9 && Math.trunc(v) % 2 === 0) k = Math.trunc(v);
  return s[Math.min(s.length - 1, Math.max(0, k))];
}

const r3 = (x) => Math.round(x * 1000) / 1000;
const laKt = (r) => r.tep.split('/').pop().startsWith('kt-');
const laBay = (r) => r.tep.split('/').pop().startsWith('bay-');

export function tomTat(ds, choi) {
  if (!ds.length) return null;
  const CHOI = new Set(choi);
  const nhom = (n) => (CHOI.has(n) ? 'choi' : n === 'khac' ? 'khac' : 'hoc');
  const cb = ds.filter((r) => CHOI.has(r.ai) && r.doTinCay >= NGUONG_CHOI);
  const oan = cb.filter((r) => !CHOI.has(r.dung));
  const that = ds.filter((r) => CHOI.has(r.dung));
  const bat = that.filter((r) => CHOI.has(r.ai) && r.doTinCay >= NGUONG_CHOI);
  const prec = {};
  for (const n of [...choi].sort()) {
    const du = ds.filter((r) => r.ai === n && r.doTinCay >= NGUONG_CHOI);
    prec[n] = du.length ? r3(du.filter((r) => r.dung === n).length / du.length) : null;
  }
  const recall = {};
  for (const n of [...choi].sort()) {
    const t = ds.filter((r) => r.dung === n);
    recall[n] = t.length ? r3(t.filter((r) => CHOI.has(r.ai) && r.doTinCay >= NGUONG_CHOI).length / t.length) : null;
  }
  return {
    soMau: ds.length,
    doChinhXac: r3(ds.filter((r) => r.dung === r.ai).length / ds.length),
    doChinhXacNhom: r3(ds.filter((r) => nhom(r.dung) === nhom(r.ai)).length / ds.length),
    precisionCanhBao: cb.length ? r3(1 - oan.length / cb.length) : null,
    recallCanhBao: that.length ? r3(bat.length / that.length) : null,
    soCanhBao: cb.length, soBaoOan: oan.length,
    precisionChoiTungNhan: prec, recallChoiTungNhan: recall,
    baoOan: oan.map((r) => r.tep),
  };
}

export function tinhChiSo(ds, cauHinh) {
  const NHAN = cauHinh.nhan;
  const mt = Object.fromEntries(NHAN.map((d) => [d, Object.fromEntries(NHAN.map((p) => [p, 0]))]));
  for (const r of ds) mt[r.dung][r.ai] += 1;
  const tungNhan = {};
  for (const n of NHAN) {
    const tp = mt[n][n];
    const duDoan = NHAN.reduce((s, d) => s + mt[d][n], 0);
    const thuc = NHAN.reduce((s, p) => s + mt[n][p], 0);
    tungNhan[n] = { precision: duDoan ? r3(tp / duDoan) : null, recall: thuc ? r3(tp / thuc) : null, soMau: thuc, soDuDoan: duDoan };
  }
  const tre = {};
  for (const k of Object.keys(ds[0]?.doTre || {})) {
    const v = ds.map((r) => r.doTre[k]);
    tre[k] = { trungVi: phanVi(v, 0.5), p95: phanVi(v, 0.95), toiDa: Math.max(...v) };
  }
  const ca = tomTat(ds, cauHinh.choi);
  return {
    ...ca,
    tungNhan, maTran: mt,
    boPhatTrien: tomTat(ds.filter((r) => !laKt(r)), cauHinh.choi),
    boKiemTra: tomTat(ds.filter(laKt), cauHinh.choi),
    doTre: tre,
    mauBay: ds.filter(laBay).map((r) => ({ tep: r.tep, ai: r.ai, luat: r.luat, tuKhoa: r.tuKhoa })),
  };
}

/** Bảng in ra màn hình (giống danh_gia.py). */
export function inChiSo(ten, c, cauHinh) {
  const d = [];
  d.push(`\n== ${ten}: ${c.soMau} mẫu`);
  d.push(`Độ chính xác 7 nhãn: ${c.doChinhXac.toFixed(3)}   theo nhóm học/chơi/khác: ${c.doChinhXacNhom.toFixed(3)}`);
  d.push(`Cảnh báo chơi (nhãn chơi, tin ≥ ${NGUONG_CHOI}): precision ${c.precisionCanhBao}  recall ${c.recallCanhBao}  (${c.soCanhBao} ảnh, báo oan ${c.soBaoOan})`);
  d.push(`  recall từng nhãn chơi ${JSON.stringify(c.recallChoiTungNhan)}  precision ${JSON.stringify(c.precisionChoiTungNhan)}`);
  for (const [nhan, k] of [['Bộ phát triển', 'boPhatTrien'], ['Bộ kiểm tra kt-*', 'boKiemTra']]) {
    const t = c[k];
    if (t) d.push(`  ${nhan}: ${t.soMau} mẫu, đúng 7 nhãn ${t.doChinhXac.toFixed(3)}, nhóm ${t.doChinhXacNhom.toFixed(3)}, cảnh báo chơi precision ${t.precisionCanhBao} recall ${t.recallCanhBao} (${t.soCanhBao} ảnh, báo oan ${t.soBaoOan})`);
  }
  d.push(`${'nhãn'.padEnd(12)} ${'prec'.padStart(6)} ${'recall'.padStart(6)} ${'mẫu'.padStart(4)} ${'đoán'.padStart(4)}`);
  const f = (x) => (x === null ? '   -  ' : x.toFixed(3).padStart(6));
  for (const n of cauHinh.nhan) {
    const t = c.tungNhan[n];
    d.push(`${n.padEnd(12)} ${f(t.precision)} ${f(t.recall)} ${String(t.soMau).padStart(4)} ${String(t.soDuDoan).padStart(4)}`);
  }
  if (c.baoOan.length) d.push(`BÁO OAN: ${c.baoOan.join(', ')}`);
  d.push('Độ trễ (ms): ' + Object.entries(c.doTre).map(([k, v]) => `${k} trung vị ${v.trungVi} p95 ${v.p95}`).join(', '));
  return d.join('\n');
}
