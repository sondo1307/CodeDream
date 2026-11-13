import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);t=list(map(int,d[1:1+n]));r=list(map(int,d[1+n:1+n+n-1]))
f=[0]*(n+1);f[1]=t[0]
for i in range(2,n+1):f[i]=min(f[i-1]+t[i-1],f[i-2]+r[i-2])
print(f[n])
