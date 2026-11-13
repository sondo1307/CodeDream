import sys
from math import isqrt
def main():
    data = sys.stdin.buffer.read().split()
    t = int(data[0]); out = []
    for i in range(t):
        d = abs(int(data[2*i+2]) - int(data[2*i+1]))
        if d == 0: out.append("0"); continue
        k = isqrt(d)
        if k * k == d: n = 2*k - 1
        elif k * (k + 1) >= d: n = 2*k
        else: n = 2*k + 1
        out.append(str(n))
    sys.stdout.write("\n".join(out) + "\n")
main()
