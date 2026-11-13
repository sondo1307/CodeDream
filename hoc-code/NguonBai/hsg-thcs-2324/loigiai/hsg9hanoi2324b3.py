import sys
def main():
    d = sys.stdin.buffer.read().split()
    n, m = int(d[0]), int(d[1])
    s = list(map(int, d[2:2+2*n:2])); e = list(map(int, d[3:3+2*n:2]))
    v = [s[i] + e[i] for i in range(n)]
    order = sorted(range(n), key=lambda i: -v[i])
    pos = [0]*n
    for k, i in enumerate(order): pos[i] = k
    sv = [v[i] for i in order]
    pref = [0]*(n+1)
    for k in range(n): pref[k+1] = pref[k] + sv[k]
    asc = sv[::-1]
    from bisect import bisect_right
    best = 0
    for j in range(n):
        cnt = n - bisect_right(asc, e[j])  # number of v > e_j
        c = min(cnt - 1, m - 1)
        if pos[j] <= c:
            add = pref[c+1] - v[j]
        else:
            add = pref[c]
        val = s[j] + e[j]*(m - c) + add
        if val > best: best = val
    print(best)
main()
