import sys
lines = [l for l in sys.stdin.read().split('\n') if l.strip()]
a = list(map(int, lines[0].split()))
b = list(map(int, lines[1].split()))
print(' '.join(str(a[i] + b[i]) for i in range(len(a))))
