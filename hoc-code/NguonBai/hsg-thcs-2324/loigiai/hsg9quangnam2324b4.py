import sys
def main():
    d = sys.stdin.buffer.read().split()
    t = int(d[0]); p = 1; out = []
    for _ in range(t):
        n, m = int(d[p]), int(d[p+1]); p += 2
        A = 1
        for x in d[p:p+n]: A *= int(x)
        p += n
        B = 1
        for x in d[p:p+m]: B *= int(x)
        p += m
        out.append("YES" if A == B else "NO")
    print("\n".join(out))
main()
