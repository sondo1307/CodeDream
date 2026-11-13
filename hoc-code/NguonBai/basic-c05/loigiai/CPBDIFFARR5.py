import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);q=int(d[1]);p=2
D=[None,[0]*(n+4),[0]*(n+4),[0]*(n+4)]
for _ in range(q):
    l=int(d[p]);r=int(d[p+1]);k=int(d[p+2]);x=int(d[p+3]);p+=4
    s=((l+k-1)//k)*k;e=(r//k)*k
    if s<=e:
        D[k][s]+=x
        if e+k<=n:D[k][e+k]-=x
for k in (1,2,3):
    A=D[k]
    for i in range(k,n+1):
        if i-k>=1:A[i]+=A[i-k]
print(*[D[1][i]+(D[2][i] if i%2==0 else 0)+(D[3][i] if i%3==0 else 0) for i in range(1,n+1)])
