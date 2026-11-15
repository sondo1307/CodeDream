WITH Ngay AS (
    SELECT NgayMuon, COUNT(*) AS SoPhieu
    FROM PhieuMuon
    GROUP BY NgayMuon
),
Nhom AS (
    SELECT NgayMuon, SoPhieu,
           DATE_SUB(NgayMuon, INTERVAL ROW_NUMBER() OVER (ORDER BY NgayMuon) DAY) AS MaChuoi
    FROM Ngay
),
Chuoi AS (
    SELECT MIN(NgayMuon) AS NgayDau, MAX(NgayMuon) AS NgayCuoi,
           COUNT(*) AS SoNgay, SUM(SoPhieu) AS SoPhieu
    FROM Nhom
    GROUP BY MaChuoi
)
SELECT NgayDau, NgayCuoi, SoNgay, SoPhieu
FROM Chuoi
WHERE SoNgay = (SELECT MAX(SoNgay) FROM Chuoi)
ORDER BY NgayDau;
