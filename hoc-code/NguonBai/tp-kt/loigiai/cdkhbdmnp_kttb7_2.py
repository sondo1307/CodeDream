import sys
n, s, i, j, h = map(int, sys.stdin.read().split()[:5])
cong_sai = h // (j - i)
dau = (s - (n - 1) * cong_sai) // 2
print(dau)
print(cong_sai)
