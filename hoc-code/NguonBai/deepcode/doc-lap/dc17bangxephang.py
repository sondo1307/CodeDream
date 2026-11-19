import sys
d = sys.stdin.read().split()
n = int(d[0])
ds = [(d[1 + 2*j], int(d[2 + 2*j])) for j in range(n)]
ds.sort(key=lambda t: (-t[1], t[0]))
for i, (ten, diem) in enumerate(ds[:5], 1):
    print(f"{i}. {ten} - {diem}")
