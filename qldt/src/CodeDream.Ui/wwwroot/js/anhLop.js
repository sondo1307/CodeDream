// Vẽ bảng đánh giá buổi học thành ảnh PNG để gửi nhóm Zalo lớp (không dùng thư viện ngoài).
const FONT = '"Be Vietnam Pro", system-ui, sans-serif';
const TIM = '#5b3a9b';
const PAD = 10;
const DONG = 21;

function catDong(ctx, chu, rong) {
  const ketQua = [];
  for (const doan of String(chu ?? '').split('\n')) {
    let dong = '';
    for (const tu of doan.split(' ')) {
      const thu = dong ? dong + ' ' + tu : tu;
      if (ctx.measureText(thu).width <= rong || !dong) {
        dong = thu;
      } else {
        ketQua.push(dong);
        dong = tu;
      }
    }
    ketQua.push(dong);
  }
  return ketQua;
}

// data: { tieuDe, thongTin, cot: [{ ten, rong }], dong: [[chuoi,...]], mau: [màu nền cột TT] }
export async function veAnh(data) {
  await document.fonts?.ready;
  const tong = data.cot.reduce((s, c) => s + c.rong, 0);
  const W = tong + 2 * 24;
  const tmp = document.createElement('canvas').getContext('2d');
  tmp.font = `14px ${FONT}`;

  const dauBang = 44;
  const cao = data.dong.map(r => Math.max(...r.map((o, i) => catDong(tmp, o, data.cot[i].rong - 2 * PAD).length)) * DONG + 2 * PAD);
  const H = 24 + 84 + dauBang + cao.reduce((s, h) => s + h, 0) + 24;

  const scale = 2;
  const cv = document.createElement('canvas');
  cv.width = W * scale;
  cv.height = H * scale;
  const ctx = cv.getContext('2d');
  ctx.scale(scale, scale);
  ctx.fillStyle = '#ffffff';
  ctx.fillRect(0, 0, W, H);

  // Khung tiêu đề.
  ctx.fillStyle = '#f1ecfa';
  ctx.fillRect(24, 24, tong, 72);
  ctx.fillStyle = TIM;
  ctx.font = `bold 20px ${FONT}`;
  ctx.textBaseline = 'top';
  ctx.fillText(data.tieuDe, 40, 36);
  ctx.fillStyle = '#333';
  ctx.font = `15px ${FONT}`;
  ctx.fillText(data.thongTin, 40, 66);

  // Đầu bảng.
  let y = 24 + 84;
  let x = 24;
  ctx.fillStyle = TIM;
  ctx.fillRect(x, y, tong, dauBang);
  ctx.fillStyle = '#fff';
  ctx.font = `bold 14px ${FONT}`;
  ctx.textBaseline = 'middle';
  for (const c of data.cot) {
    ctx.fillText(c.ten, x + PAD, y + dauBang / 2);
    x += c.rong;
  }
  y += dauBang;

  // Các dòng.
  ctx.textBaseline = 'top';
  data.dong.forEach((r, ri) => {
    x = 24;
    ctx.fillStyle = ri % 2 ? '#faf8fd' : '#ffffff';
    ctx.fillRect(x, y, tong, cao[ri]);
    r.forEach((o, ci) => {
      if (ci === 2 && data.mau?.[ri]) {
        ctx.fillStyle = data.mau[ri];
        ctx.fillRect(x + 4, y + 4, data.cot[ci].rong - 8, cao[ri] - 8);
      }
      ctx.fillStyle = '#222';
      ctx.font = `${ci === 1 ? 'bold ' : ''}14px ${FONT}`;
      catDong(ctx, o, data.cot[ci].rong - 2 * PAD).forEach((d, i) => ctx.fillText(d, x + PAD, y + PAD + i * DONG));
      x += data.cot[ci].rong;
    });
    ctx.strokeStyle = '#ddd';
    ctx.beginPath();
    ctx.moveTo(24, y + cao[ri]);
    ctx.lineTo(24 + tong, y + cao[ri]);
    ctx.stroke();
    y += cao[ri];
  });

  // Đường dọc giữa các cột.
  x = 24;
  ctx.strokeStyle = '#ddd';
  for (const c of data.cot.slice(0, -1)) {
    x += c.rong;
    ctx.beginPath();
    ctx.moveTo(x, 24 + 84 + dauBang);
    ctx.lineTo(x, y);
    ctx.stroke();
  }
  ctx.strokeRect(24, 24 + 84, tong, y - 24 - 84);
  return cv.toDataURL('image/png');
}
