import sys
m,n=map(int,sys.stdin.read().split())
print(sum(x for x in range(m,n+1) if x%2==0 and x%6))
