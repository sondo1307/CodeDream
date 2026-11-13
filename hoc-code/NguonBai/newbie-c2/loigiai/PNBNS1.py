import sys
v=sys.stdin.read().split()
print('YES' if len(set(map(int,v)))==5 else 'NO')
