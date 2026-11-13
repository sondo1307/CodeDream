import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=d[1:1+n]
a=list(map(int,a))
print('YES' if a==a[::-1] else 'NO')
