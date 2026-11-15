SELECT vp.MaVP, vp.ThanhPho, d.TenDong
FROM VanPhong vp, DongSanPham d
WHERE vp.QuocGia = 'Viet Nam'
  AND d.MoTa IS NOT NULL;
