import sys
d=sys.stdin.buffer.read().split()
n,q=int(d[0]),int(d[1]);a=list(map(int,d[2:2+n]));c=[0]*(n+2)
for t in d[2+n:2+n+q]:
    x=int(t);c[x]+=x
for i in range(1,n+1):
    v=c[i]+c[i-1]+c[i+1];a[i-1]+=v
print(" ".join(map(str,a)))
