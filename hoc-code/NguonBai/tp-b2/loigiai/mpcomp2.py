import sys
a, b = map(int, sys.stdin.read().split()[:2])
print('YES' if a >= b else 'NO')
