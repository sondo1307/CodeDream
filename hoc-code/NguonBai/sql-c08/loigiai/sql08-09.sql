SELECT MaSP,
       LEFT(TenSP, LOCATE(' 1:', TenSP) - 1) AS TenMoHinh,
       SUBSTRING(TenSP, LOCATE(' 1:', TenSP) + 1) AS TiLe
FROM SanPham
WHERE LOCATE(' 1:', TenSP) > 0
ORDER BY SUBSTRING_INDEX(TenSP, ':', -1) + 0, MaSP;
