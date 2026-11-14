import sys
n = int(sys.stdin.read().split()[0])
M = 10**9 + 7
# So hang thu k: (6k - 3) * (6k - 1) * (6k + 2) = 216k^3 - 72k^2 - 30k + 6
s1 = n * (n + 1) // 2
s2 = n * (n + 1) * (2 * n + 1) // 6
s3 = s1 * s1
print((216 * s3 - 72 * s2 - 30 * s1 + 6 * n) % M)
