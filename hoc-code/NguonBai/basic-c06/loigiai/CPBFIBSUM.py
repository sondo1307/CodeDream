import sys
sys.set_int_max_str_digits(0)
n = int(sys.stdin.read())
f = [1, 2]
while f[-1] <= n: f.append(f[-1] + f[-2])
r = []
if n in f and n > 2:
    i = f.index(n); print(f[i - 2], f[i - 1]); sys.exit()
for x in reversed(f):
    if x <= n: r.append(x); n -= x
print(' '.join(map(str, reversed(r))))
