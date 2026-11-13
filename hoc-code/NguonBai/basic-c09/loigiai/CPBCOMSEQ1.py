import sys
d = sys.stdin.buffer.read().split()
m, n = int(d[0]), int(d[1])
a = d[2:2+m]; b = d[2+m:2+m+n]
# bit-parallel LCS
masks = {}
for j, x in enumerate(b):
    masks[x] = masks.get(x, 0) | (1 << j)
full = (1 << n) - 1
S = full
for x in a:
    u = S & masks.get(x, 0)
    S = ((S + u) | (S - u)) & full
print(n - bin(S).count('1'))
