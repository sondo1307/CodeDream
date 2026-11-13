import sys
d=sys.stdin.buffer.read().split();N,K=int(d[0]),int(d[1])
P=[[0]*(N+1) for _ in range(N+1)];p=2
for i in range(N):
    r=P[i+1];u=P[i];s=0
    for j in range(N):
        s+=int(d[p]);p+=1;r[j+1]=u[j+1]+s
best=None
for i in range(K,N+1):
    A=P[i];B=P[i-K]
    for j in range(K,N+1):
        v=A[j]-A[j-K]-B[j]+B[j-K]
        if best is None or v>best:best=v
print(best)
