// Hộp xác nhận trong trang thay cho window.confirm: một số trình duyệt (khung trình duyệt nhúng trong ứng dụng,
// hoặc khi người dùng đã chọn "chặn hộp thoại") trả false ngay mà không hiện gì, làm nút Xoá / Đã thanh toán im lặng.
// Gọi từ Blazor: await JS.InvokeAsync<bool>("cdXacNhan", "Câu hỏi?") — trả Promise<bool>.
(function () {
    function tao(tag, css, text) {
        var e = document.createElement(tag);
        if (css) e.style.cssText = css;
        if (text != null) e.textContent = text;
        return e;
    }

    window.cdXacNhan = function (cauHoi) {
        return new Promise(function (xong) {
            var truocDo = document.activeElement;
            var nen = tao('div', 'position:fixed;inset:0;z-index:2000;background:rgba(0,0,0,.55);display:flex;align-items:center;justify-content:center;padding:16px');
            nen.setAttribute('role', 'presentation');
            var hop = tao('div', 'background:var(--tblr-bg-surface,#1f2433);color:var(--tblr-body-color,#e6e7eb);border:1px solid var(--tblr-border-color,#333a4d);border-radius:10px;max-width:460px;width:100%;box-shadow:0 10px 40px rgba(0,0,0,.4)');
            hop.setAttribute('role', 'alertdialog');
            hop.setAttribute('aria-modal', 'true');
            var noiDung = tao('div', 'padding:20px 20px 12px;white-space:pre-line;font-size:15px;line-height:1.5', String(cauHoi == null ? '' : cauHoi));
            noiDung.id = 'cd-xac-nhan-nd';
            hop.setAttribute('aria-describedby', noiDung.id);
            var chan = tao('div', 'display:flex;justify-content:flex-end;gap:8px;padding:8px 20px 18px');
            var huy = tao('button', '', 'Huỷ');
            huy.type = 'button';
            huy.className = 'btn btn-secondary';
            var ok = tao('button', '', 'Đồng ý');
            ok.type = 'button';
            ok.className = 'btn btn-primary';
            chan.appendChild(huy);
            chan.appendChild(ok);
            hop.appendChild(noiDung);
            hop.appendChild(chan);
            nen.appendChild(hop);

            var daXong = false;
            function dong(kq) {
                if (daXong) return;
                daXong = true;
                document.removeEventListener('keydown', phim, true);
                nen.remove();
                try { if (truocDo && truocDo.focus) truocDo.focus(); } catch (e) { }
                xong(kq);
            }
            function phim(e) {
                if (e.key === 'Escape') { e.preventDefault(); e.stopPropagation(); dong(false); }
                else if (e.key === 'Enter') { e.preventDefault(); e.stopPropagation(); dong(document.activeElement !== huy); }
                else if (e.key === 'Tab') {
                    // Giữ tiêu điểm trong hộp.
                    e.preventDefault();
                    (document.activeElement === ok ? huy : ok).focus();
                }
            }
            huy.addEventListener('click', function () { dong(false); });
            ok.addEventListener('click', function () { dong(true); });
            nen.addEventListener('mousedown', function (e) { if (e.target === nen) dong(false); });
            document.addEventListener('keydown', phim, true);
            document.body.appendChild(nen);
            ok.focus();
        });
    };
})();
