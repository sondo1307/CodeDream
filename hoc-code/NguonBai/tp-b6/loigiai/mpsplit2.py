import sys
lines = sys.stdin.read().split('\n')
a = list(map(int, lines[0].split()))
k = int(lines[1])
b = a[:k][::-1] + a[k:][::-1]
print(' '.join(map(str, b)))
