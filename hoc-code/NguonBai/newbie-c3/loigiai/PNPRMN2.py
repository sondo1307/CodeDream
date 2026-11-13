import sys
m,n=map(int,sys.stdin.read().split())
print(*range(m,n-1,-1))
