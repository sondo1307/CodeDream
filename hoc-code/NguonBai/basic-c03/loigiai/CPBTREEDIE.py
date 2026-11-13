import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:1+n]))
dead=[False]*(n+2);c=0
for i in sorted(range(n),key=lambda i:(a[i],i)):
    if dead[i+1]: continue
    c+=1;dead[i]=dead[i+1]=dead[i+2]=True
print(c)
