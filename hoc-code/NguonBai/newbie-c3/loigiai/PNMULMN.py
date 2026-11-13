import sys
m,n=map(int,sys.stdin.read().split())
p=1
for x in range(m,n+1): p*=x
print(p)
