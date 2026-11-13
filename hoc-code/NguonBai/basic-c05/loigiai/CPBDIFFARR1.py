import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);q=int(d[1]);D=[0]*(n+2);p=2
for _ in range(q):
    t=d[p];l=int(d[p+1]);r=int(d[p+2]);x=int(d[p+3]);p+=4
    if t==b'2':x=-x
    D[l]+=x;D[r+1]-=x
s=0;o=[]
for i in range(1,n+1):s+=D[i];o.append(s)
print(*o)
