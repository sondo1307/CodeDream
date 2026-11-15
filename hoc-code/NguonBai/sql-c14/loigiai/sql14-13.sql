WITH Thang AS (
    -- mỗi tháng có đơn một dòng: ngày đầu tháng và số đơn
    SELECT DATE_FORMAT(NgayDat, '%Y-%m-01') AS DauThang, COUNT(*) AS SoDon
    FROM DonHang
    GROUP BY DATE_FORMAT(NgayDat, '%Y-%m-01')
),
Nhom AS (
    -- tháng liên tiếp => (số thứ tự tháng - số thứ tự dòng) không đổi
    SELECT DauThang, SoDon,
           TIMESTAMPDIFF(MONTH, '2000-01-01', DauThang)
             - ROW_NUMBER() OVER (ORDER BY DauThang) AS MaChuoi
    FROM Thang
)
SELECT DATE_FORMAT(MIN(DauThang), '%Y-%m') AS ThangDau,
       DATE_FORMAT(MAX(DauThang), '%Y-%m') AS ThangCuoi,
       COUNT(*)   AS SoThang,
       SUM(SoDon) AS SoDon
FROM Nhom
GROUP BY MaChuoi
ORDER BY ThangDau;
