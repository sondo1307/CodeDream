n = int(input())
ds = list(map(int, input().split()))
best_len, best_start = 1, 0
cur_len, cur_start = 1, 0
for i in range(1, n):
    if ds[i] > ds[i - 1]:
        cur_len += 1
    else:
        cur_len = 1
        cur_start = i
    if cur_len > best_len:
        best_len = cur_len
        best_start = cur_start
print(best_len, best_start + 1, best_start + best_len)
