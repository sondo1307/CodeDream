import sys
from fractions import Fraction
def main():
    d = sys.stdin.read().split()
    M = int(d[0]); n = int(d[1]); a = [int(x) for x in d[2:2 + n]]
    # states: set of (completed_sum, sign, current_term)
    st = {(Fraction(0), 1, Fraction(a[0]))}
    for i in range(1, n):
        x = a[i]; ns = set()
        for s, sg, t in st:
            done = s + sg * t
            ns.add((done, 1, Fraction(x)))
            ns.add((done, -1, Fraction(x)))
            ns.add((s, sg, t * x))
            ns.add((s, sg, t / x))
        st = ns
    best = None
    for s, sg, t in st:
        v = s + sg * t
        if v <= M and (best is None or v > best):
            best = v
    if best is None:
        print(0)
    else:
        # exact rounding half away from zero to 3 decimals
        neg = best < 0
        b = -best if neg else best
        q = (b * 1000 * 2 + 1) // 2  # floor(b*1000 + 0.5)
        ip, fp = divmod(int(q), 1000)
        r = "%d.%03d" % (ip, fp)
        if neg and q != 0:
            r = "-" + r
        print(r)
main()
