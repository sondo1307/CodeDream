import sys
from collections import Counter
def sums(vs):
    c = [(0, 0)]
    for x, y in vs:
        c = c + [(a + x, b + y) for a, b in c]
    return c
def main():
    d = list(map(int, sys.stdin.read().split()))
    n, U, V = d[0], d[1], d[2]
    vs = [(d[3 + 2 * i], d[4 + 2 * i]) for i in range(n)]
    h = n // 2
    A = sums(vs[:h]); B = Counter(sums(vs[h:]))
    print(sum(B.get((U - a, V - b), 0) for a, b in A))
main()
