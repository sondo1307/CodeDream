import sys
d=sys.stdin.buffer.read().split(); n=int(d[0]); m=int(d[1])
f=sorted(zip(map(int,d[2:2+2*m:2]),map(int,d[3:3+2*m:2]))); c=0
for p,a in f:
    if n<=0: break
    t=min(a,n); c+=t*p; n-=t
print(c)
