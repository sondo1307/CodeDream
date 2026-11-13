import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=d[1:1+n]
a=list(map(int,a))
r=[0]*n;s=0
for i in range(n-1,-1,-1):
    s+=a[i];r[i]=s
print(' '.join(map(str,r)))
