n,m=map(int,open(0).read().split())
f=1%m;s=0
for i in range(1,n+1):
    f=f*i%m;s=(s+f)%m
print(s%m)
