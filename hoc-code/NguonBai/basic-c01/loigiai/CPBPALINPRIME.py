import sys
import numpy as np
def main():
    L, R = map(int, sys.stdin.read().split()[:2])
    PR = set([2,3,5,7,11,13,17,19,23,29,31,37,41,43,47,53,59,61,67,71,73,79,83,89,97,101,103,107,109,113])
    isp = np.zeros(200, dtype=bool)
    for p in PR: isp[p] = True
    total = 0
    for ln in range(len(str(L)), len(str(R)) + 1):
        h = (ln + 1) // 2
        half = np.arange(10 ** (h - 1), 10 ** h, dtype=np.int64)
        digs = []
        x = half.copy()
        for _ in range(h):
            digs.append(x % 10); x //= 10
        # digs[0] = last digit of half
        s = sum(digs)
        rest = digs if ln % 2 == 0 else digs[1:]
        if ln % 2 == 1:
            ds = 2 * s - digs[0]
        else:
            ds = 2 * s
        val = half.copy()
        for d in rest:
            val = val * 10 + d
        m = (val >= L) & (val <= R) & isp[ds]
        total += int(m.sum())
    print(total)
main()
