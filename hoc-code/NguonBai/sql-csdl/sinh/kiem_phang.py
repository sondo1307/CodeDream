import sys, os
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'tools'))
from chay_sql import chay
FD = [('PhieuMuonPhang', 'MaPhieu', ['NgayMuon', 'MaDG', 'HoTen', 'Lop']), ('PhieuMuonPhang', 'MaDG', ['HoTen', 'Lop']),
      ('PhieuMuonPhang', 'MaSach', ['TenSach', 'TacGia', 'MaTL', 'TenTL']), ('PhieuMuonPhang', 'MaTL', ['TenTL']),
      ('DiemPhang', 'MaHS', ['TenHS', 'MaLop', 'TenGVCN']), ('DiemPhang', 'MaLop', ['TenGVCN']), ('DiemPhang', 'MaMon', ['TenMon'])]
for ten in ['phang', 'phang_an1', 'phang_an2', 'phang_an3']:
    print('==', ten)
    for b, x, ys in FD:
        for y in ys:
            kq = chay(ten, f"SELECT {x}, COUNT(DISTINCT {y}) n FROM {b} GROUP BY {x} HAVING COUNT(DISTINCT {y})>1 ORDER BY {x}")
            dong = kq.split('\n')[1:]
            if dong: print(f'  {b}: {x} -> {y} VI PHAM tai', [d.split('\t')[0] for d in dong])
