x,n=map(int,input().split());M=10**9+7
p=1;f=0
for _ in range(n):
    p=p*x%M;f=(f+p)%M
print(f)
