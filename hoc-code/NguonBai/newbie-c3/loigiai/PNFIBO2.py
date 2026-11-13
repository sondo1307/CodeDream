n=int(input());M=10**9+7
a,b,s=1,1,0
for _ in range(n):
    s=(s+a)%M;a,b=b,(a+b)%M
print(s)
