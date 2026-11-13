import sys
d=sys.stdin.buffer.read().split()
n,q=int(d[0]),int(d[1]);a=list(map(int,d[2:2+n]));c=[0]*(n+2);k=2+n
for _ in range(q):
    x,y=int(d[k]),int(d[k+1]);k+=2;c[x]+=1;c[y+1]-=1
s=0
for i in range(1,n+1):
    s+=c[i];a[i-1]+=s
print(" ".join(map(str,a)))
