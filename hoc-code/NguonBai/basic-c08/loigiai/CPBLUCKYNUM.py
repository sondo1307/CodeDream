import sys
def solve(x):
    par = {}
    q = []
    for d in (6, 8):
        r = d % x
        if r not in par:
            par[r] = (None, d); q.append(r)
    length = 1
    while q:
        if 0 in par:
            res = []; r = 0
            while r is not None:
                p, d = par[r]; res.append(str(d)); r = p
            return ''.join(reversed(res))
        if length == 18:
            break
        nq = []
        for r in q:
            for d in (6, 8):
                nr = (r * 10 + d) % x
                if nr not in par:
                    par[nr] = (r, d); nq.append(nr)
        q = nq; length += 1
    return "-1"
def main():
    d = sys.stdin.read().split()
    t = int(d[0])
    print("\n".join(solve(int(x)) for x in d[1:1 + t]))
main()
