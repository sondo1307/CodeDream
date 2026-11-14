import sys
lines = sys.stdin.read().split('\n')
a = list(map(int, lines[0].split()))
k = int(lines[1])
a.append(k)
a.sort(reverse=True)
print(' '.join(map(str, a)))
