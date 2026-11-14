import sys
lines = sys.stdin.read().split('\n')
n = int(lines[0])
s = lines[1].rstrip('\r') if len(lines) > 1 else ''
for i in range(n):
    print(s)
