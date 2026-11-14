import sys
s1, v1, s2, v2 = map(int, sys.stdin.read().split()[:4])
# Blue den som hon: s1/v1 < s2/v2
print("YES" if s1 * v2 < s2 * v1 else "NO")
