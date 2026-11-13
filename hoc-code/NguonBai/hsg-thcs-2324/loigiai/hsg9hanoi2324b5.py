import sys
from bisect import bisect_right
MOD = 10**9 + 7
def main():
    d = sys.stdin.buffer.read().split()
    n = int(d[0])
    st = []; en = []; ct = []
    prod = 1
    out = []
    for i in range(n):
        L = int(d[1+2*i]); R = int(d[2+2*i])
        hi = bisect_right(st, R) - 1
        lo = hi
        while lo >= 0 and en[lo] >= L:
            lo -= 1
        lo += 1
        nl, nr, nc = L, R, 1
        if lo <= hi:
            for t in range(lo, hi+1):
                prod = prod * pow(ct[t], MOD-2, MOD) % MOD
                nc += ct[t]
            nl = min(nl, st[lo]); nr = max(nr, en[hi])
            del st[lo:hi+1]; del en[lo:hi+1]; del ct[lo:hi+1]
        ins = lo if lo <= hi else hi + 1
        st.insert(ins, nl); en.insert(ins, nr); ct.insert(ins, nc)
        prod = prod * nc % MOD
        out.append(prod)
    print("\n".join(map(str, out)))
main()
