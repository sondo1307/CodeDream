import sys
from math import isqrt
def main():
    data = sys.stdin.buffer.read().split()
    n = int(data[0])
    N = 10 ** 6
    s = bytearray([1]) * (N + 1); s[0] = s[1] = 0
    for i in range(2, int(N ** 0.5) + 1):
        if s[i]: s[i*i::i] = bytearray(len(range(i*i, N + 1, i)))
    out = []
    for k in range(n):
        a = int(data[1 + k]); r = isqrt(a)
        out.append("YES" if r * r == a and s[r] else "NO")
    sys.stdout.write("\n".join(out) + "\n")
main()
