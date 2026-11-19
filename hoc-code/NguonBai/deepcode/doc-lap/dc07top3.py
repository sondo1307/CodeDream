import sys
a = sorted((int(x) for x in sys.stdin.read().split()), reverse=True)
print(*a[:3])
