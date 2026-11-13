import sys
sys.set_int_max_str_digits(0)
m = int(sys.stdin.read())
ans = 0
for n in range(max(1, m - 9 * (len(str(m)) + 1)), m):
    if n + sum(map(int, str(n))) == m:
        ans = n; break
print(ans)
