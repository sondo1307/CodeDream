x,n=map(int,open(0).read().split())
M=10**9+7
s=0
for i in range(1,n+1):
    s+=(-1)**(i-1)*x**i
print(s%M)
