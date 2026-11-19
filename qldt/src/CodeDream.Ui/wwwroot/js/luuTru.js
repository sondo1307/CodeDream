// Kho lưu trữ file: tải xuống và xem trước nội dung nhận từ API (có token) qua blob URL.

async function taoUrl(luong, loai) {
  const buf = await luong.arrayBuffer();
  return URL.createObjectURL(new Blob([buf], { type: loai || 'application/octet-stream' }));
}

// Tải file lên bằng chính trình duyệt (XMLHttpRequest đọc thẳng từ đĩa, không nạp cả file vào bộ nhớ trang),
// báo tiến độ về .NET qua dotnet.invokeMethodAsync('TienDoTaiLen', daGui, tong).
export function taiLen(inputId, chiSo, url, token, dotnet) {
  return new Promise(resolve => {
    const file = document.getElementById(inputId)?.files?.[chiSo];
    if (!file) { resolve({ status: 0, body: '{"message":"Không đọc được file đã chọn, hãy chọn lại."}' }); return; }
    const fd = new FormData();
    fd.append('files', file, file.name);
    const xhr = new XMLHttpRequest();
    xhr.open('POST', url);
    if (token) xhr.setRequestHeader('Authorization', 'Bearer ' + token);
    let lanCuoi = 0;
    xhr.upload.onprogress = e => {
      const bay = Date.now();
      if (e.lengthComputable && (bay - lanCuoi > 250 || e.loaded === e.total)) {
        lanCuoi = bay;
        dotnet.invokeMethodAsync('TienDoTaiLen', e.loaded, e.total).catch(() => { });
      }
    };
    xhr.onload = () => resolve({ status: xhr.status, body: xhr.responseText || '' });
    xhr.onerror = () => resolve({ status: 0, body: '{"message":"Mất kết nối khi tải lên."}' });
    xhr.onabort = () => resolve({ status: 0, body: '{"message":"Đã huỷ tải lên."}' });
    xhr.send(fd);
  });
}

// Mở link tải xuống tạm thời: trình duyệt tự tải (có thanh tiến độ, không giới hạn bởi bộ nhớ trang).
export function moLink(url) {
  const a = document.createElement('a');
  a.href = url;
  a.target = '_blank';   // file tải về bình thường; nếu link lỗi thì báo ở tab mới, không thay mất trang đang dùng
  a.rel = 'noopener';
  document.body.appendChild(a);
  a.click();
  a.remove();
}

export function taoUrlXem(luong, loai) {
  return taoUrl(luong, loai);
}

export function huyUrl(url) {
  if (url) URL.revokeObjectURL(url);
}

// Hộp thoại hiện sau khi trang đã tải nên thuộc tính autofocus không có tác dụng: focus và chọn sẵn tên.
export function focusOTen() {
  const o = document.querySelector('.modal input.form-control');
  if (o) { o.focus(); o.select(); }
}
