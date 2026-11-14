import sys
r, a = map(int, sys.stdin.read().split()[:2])
# chu vi = 2 * 3.14 * r = 628 * r / 100 ; tính bằng số nguyên để tránh sai số
so_coc = (628 * r) // (100 * a)
print(so_coc - 1)
