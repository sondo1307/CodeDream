n = int(input())
tong = {}
for i in range(n):
    noi_dung, tien = input().strip().split("|")
    tong[noi_dung] = tong.get(noi_dung, 0) + int(tien)
for noi_dung, tien in tong.items():
    print(f"{noi_dung}: {tien}")
