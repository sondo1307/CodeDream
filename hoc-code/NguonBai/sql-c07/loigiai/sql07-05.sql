SELECT QuocGia, ThanhPho,
       COUNT(*)           AS SoKhach,
       MAX(HanMucTinDung) AS HanMucCaoNhat
FROM KhachHang
WHERE HanMucTinDung > 0
GROUP BY QuocGia, ThanhPho
ORDER BY QuocGia, ThanhPho;
