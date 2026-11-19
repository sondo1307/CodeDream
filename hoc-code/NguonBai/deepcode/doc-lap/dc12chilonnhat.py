import sys
lines = sys.stdin.read().split('\n')
n = int(lines[0])
best = None
for i in range(1, n + 1):
    line = lines[i].rstrip('\r')
    parts = line.split('|')
    loai = parts[1]
    noidung = '|'.join(parts[2:-1])
    tien = int(parts[-1])
    if loai == 'CHI' and (best is None or tien > best[1]):
        best = (noidung, tien)
if best is None:
    print('Khong co khoan chi')
else:
    print(f'Chi lon nhat: {best[0]} - {best[1]}')
