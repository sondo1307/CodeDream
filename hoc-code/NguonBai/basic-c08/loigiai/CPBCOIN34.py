import sys
def main():
    d = sys.stdin.read().split()
    t = int(d[0])
    xu = [2, 3, 5]
    while len(xu) < 34: xu.append(xu[-1] + xu[-2] + xu[-3])
    pre = [0]
    for v in xu: pre.append(pre[-1] + v)
    sys.setrecursionlimit(10000)
    out = []
    for tc in range(1, t + 1):
        X = int(d[tc])
        memo = {}
        def f(i, r):  # use coins xu[0..i-1], sum exactly r, max count, -1 if impossible
            if r == 0: return 0
            if i == 0 or r > pre[i] or r < 0: return -1
            if r == pre[i]: return i
            key = (i, r)
            if key in memo: return memo[key]
            best = -1
            if xu[i - 1] <= r:
                v = f(i - 1, r - xu[i - 1])
                if v >= 0: best = v + 1
            v = f(i - 1, r)
            if v > best: best = v
            memo[key] = best
            return best
        out.append("Case #%d: %d" % (tc, f(34, X)))
    print("\n".join(out))
main()
