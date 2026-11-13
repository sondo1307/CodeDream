import sys
def main():
    d = sys.stdin.read().split(); p = 0
    n = int(d[p]); m = int(d[p + 1]); p += 2
    price = []; mask = []
    for i in range(n):
        t = int(d[p]); k = int(d[p + 1]); p += 2
        mk = 0
        for j in range(k):
            s = int(d[p + j])
            if 1 <= s <= m: mk |= 1 << (s - 1)
        p += k
        price.append(t); mask.append(mk)
    full = (1 << m) - 1
    best = [float('inf'), None]
    sys.setrecursionlimit(10000)
    def dfs(cov, cost, chosen, banned):
        if cost >= best[0]: return
        if cov == full:
            best[0] = cost; best[1] = list(chosen); return
        unc = full & ~cov
        low = unc & -unc
        cand = [i for i in range(n) if not (banned >> i) & 1 and mask[i] & low]
        cand.sort(key=lambda i: price[i])
        b = banned
        for i in cand:
            chosen.append(i)
            dfs(cov | mask[i], cost + price[i], chosen, b | (1 << i))
            chosen.pop()
            b |= 1 << i
    dfs(0, 0, [], 0)
    print(best[0])
    print(" ".join(str(i + 1) for i in sorted(best[1])))
main()
