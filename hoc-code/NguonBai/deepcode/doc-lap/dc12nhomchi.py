import sys
lines = sys.stdin.read().split('\n')
n = int(lines[0])
tong = {}
for i in range(1, n + 1):
    noidung, tien = lines[i].rstrip('\r').rsplit('|', 1)
    tong[noidung] = tong.get(noidung, 0) + int(tien)
for k, v in tong.items():
    print(f'{k}: {v}')
