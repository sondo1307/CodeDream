import sys
T=8640000
d=sys.stdin.buffer.read().split();n=int(d[0])
iv=sorted((int(d[1+2*i]),int(d[2+2*i])) for i in range(n))
p=1+2*n;P1,Q1,R1,S1=(int(x) for x in d[p:p+4])
U=[]
for a,b in iv:
    if U and a<=U[-1][1]+1:
        if b>U[-1][1]:U[-1][1]=b
    else:U.append([a,b])
print(1 if any(a<=P1 and Q1<=b for a,b in U) else 0)
print(0 if any(not(b<R1 or a>S1) for a,b in U) else 1)
bc=max(U,key=lambda x:(x[1]-x[0],-x[0]))
print(bc[0],bc[1])
G=[];prev=-1
for a,b in U:
    if a>prev+1:G.append((prev+1,a-1))
    prev=b
if prev<T:G.append((prev+1,T))
if G:
    g=max(G,key=lambda x:(x[1]-x[0],-x[0]));print(g[0],g[1])
else:print(-1,-1)
