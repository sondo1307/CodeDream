import sys
def main():
    d = sys.stdin.buffer.read().split()
    m = int(d[0]); n = int(d[1])
    xs = list(map(int, d[2:2+m]))
    mx = max(xs); cnt = [0]*(mx+1)
    for x in xs: cnt[x] += 1
    tot = 0; c = 0; v = mx
    while n > 0 and v > 0:
        c += cnt[v]
        t = c if c < n else n
        tot += t*v; n -= t; v -= 1
    print(tot)
main()
