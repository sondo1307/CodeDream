import sys
data = sys.stdin.read().split()
n = int(data[0])
a = [int(v) for v in data[1:1 + n]]
best_len, best_s = 1, 0
s = 0
for i in range(1, n):
    if a[i] <= a[i - 1]:
        s = i
    if i - s + 1 > best_len:
        best_len, best_s = i - s + 1, s
print(best_len, best_s + 1, best_s + best_len)
