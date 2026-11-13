import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);k=int(d[1]);bad=set(map(int,d[2:2+k]))
M=10**9+7;f=[0]*(n+2);f[1]=1
for i in range(2,n+1):
    f[i]=0 if i in bad else (f[i-1]+f[i-2])%M
print(f[n]%M)
