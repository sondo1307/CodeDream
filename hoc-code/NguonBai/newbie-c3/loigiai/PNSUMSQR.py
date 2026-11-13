import sys
m,n=map(int,sys.stdin.read().split())
print(sum(x*x for x in range(m,n+1)))
