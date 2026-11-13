import sys
from itertools import combinations
n, k = map(int, sys.stdin.read().split()[:2])
res = [" ".join(map(str, c)) for c in combinations(range(1, n + 1), k)]
sys.stdout.write("\n".join(res) + ("\n" if res else ""))
