import sys
d = sys.stdin.read().split()
n = int(d[0])
a = sorted(map(int, d[1:1 + n]), reverse=True)
for i, v in enumerate(a[:3], 1):
    print(f"{i}. {v}")
