import sys
d=sys.stdin.buffer.read().split();n=int(d[0])
a=[list(map(int,d[1+i*n:1+(i+1)*n])) for i in range(n)]
P=[[0]*(n+1) for _ in range(n+1)]
for i in range(n):
    s=0;Pi=P[i];Pn=P[i+1];ai=a[i]
    for j in range(n):
        s+=ai[j];Pn[j+1]=Pi[j+1]+s
out=[]
k=1 if n%2 else 2
while k<=n:
    lo=(n-k)//2;hi=lo+k
    out.append(P[hi][hi]-P[lo][hi]-P[hi][lo]+P[lo][lo]);k+=2
print('\n'.join(map(str,out)))
