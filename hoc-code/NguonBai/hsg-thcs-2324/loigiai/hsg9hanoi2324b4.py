import sys
import numpy as np
from bisect import bisect_right
def main():
    d = sys.stdin.buffer.read().split()
    n, m, q, k = int(d[0]), int(d[1]), int(d[2]), int(d[3])
    a = np.array(d[4:4+n*m], dtype=np.int64)
    r = a % k
    order = np.argsort(r, kind='stable')
    rs = r[order].tolist()
    cols = (order % m).tolist()
    ans = {}
    cur = -1; tails = []
    for idx in range(len(rs)):
        x = rs[idx]
        if x != cur:
            if cur >= 0: ans[cur] = len(tails)
            cur = x; tails = []
        c = cols[idx]
        p = bisect_right(tails, c)
        if p == len(tails): tails.append(c)
        else: tails[p] = c
    if cur >= 0: ans[cur] = len(tails)
    qs = d[4+n*m:4+n*m+q]
    print("\n".join(str(ans.get(int(x), 0)) for x in qs))
main()
