import sys
d=sys.stdin.buffer.read().split()
n=int(d[0])
print(n*(n+1)//2-sum(map(int,d[1:n])))
