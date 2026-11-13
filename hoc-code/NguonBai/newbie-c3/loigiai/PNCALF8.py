x,n=map(int,input().split());M=10**9+7
p=x*x%M;t=1;s=0
for _ in range(n):
    t=t*p%M;s=(s+t)%M
print(s)
