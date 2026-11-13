import sys
from bisect import bisect_right
def main():
    data = sys.stdin.buffer.read().split()
    t = int(data[0])
    N = 1100000
    s = bytearray([1]) * (N + 1); s[0] = s[1] = 0
    for i in range(2, int(N ** 0.5) + 1):
        if s[i]: s[i*i::i] = bytearray(len(range(i*i, N + 1, i)))
    pr = [i for i in range(N + 1) if s[i]]
    prods = []
    for i in range(len(pr) - 2):
        v = pr[i] * pr[i+1] * pr[i+2]
        if v > 10 ** 18: break
        prods.append(v)
    out = []
    for k in range(t):
        n = int(data[1 + k])
        j = bisect_right(prods, n)
        out.append(str(prods[j-1]) if j else "-1")
    print("\n".join(out))
main()
