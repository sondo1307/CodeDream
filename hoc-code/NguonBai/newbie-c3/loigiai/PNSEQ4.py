import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=list(map(int,d[1:1+n]))
b=u=v=1
for i in range(1,n):
    u=u+1 if a[i]>a[i-1] else 1
    v=v+1 if a[i]<a[i-1] else 1
    b=max(b,u,v)
print(b)
