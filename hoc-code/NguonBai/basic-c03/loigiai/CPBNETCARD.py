import sys
d=sys.stdin.buffer.read().split();n,k=int(d[0]),int(d[1])
T=[(int(d[2+3*i]),int(d[3+3*i]),int(d[4+3*i])) for i in range(k)]
q=[2]*(n+1)
for i,j,v in T:
    if v==1: q[i]=q[j]=1
for i,j,v in T:
    if v==0:
        if i==j: q[i]=0
        elif q[i]==1: q[j]=0
        elif q[j]==1: q[i]=0
print(" ".join(map(str,q[1:])))
