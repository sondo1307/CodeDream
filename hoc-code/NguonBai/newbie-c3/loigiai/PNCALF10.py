x,n=map(int,open(0).read().split())
M=10**9+7
s=0
for k in range(1,n+1):
    s+=(-1)**k*(x**(2*k-1)+x**(2*k))
print(s%M)
