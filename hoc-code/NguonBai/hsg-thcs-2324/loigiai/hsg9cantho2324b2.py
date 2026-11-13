import sys
def main():
    d = sys.stdin.buffer.read().split()
    n, k = int(d[0]), int(d[1])
    a = list(map(int, d[2:2+n]))
    best = 0; s = 0; l = 0
    for r in range(n):
        s += a[r]
        while s > k:
            s -= a[l]; l += 1
        if r - l + 1 > best: best = r - l + 1
    print(best)
main()
