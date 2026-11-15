UPDATE SanPham SET GiaBan = ROUND(GiaBan * 1.1, -3) WHERE (MaDong = 1 OR MaDong = 2) AND SoLuongTon < 20;
