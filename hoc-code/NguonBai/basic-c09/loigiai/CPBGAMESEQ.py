import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);k=int(d[1]);a=list(map(int,d[2:2+n]))
f=[0]*(n+1)
for i in range(1,n+1):f[i]=a[i-1]+max(f[max(0,i-k):i])
print(max(f))
