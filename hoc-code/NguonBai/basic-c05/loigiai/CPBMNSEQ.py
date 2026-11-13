import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);O=100001;D=[0]*(2*O+3)
for i in range(n):
    a=int(d[1+2*i]);b=int(d[2+2*i])
    if a>b:a,b=b,a
    D[a+O]+=1;D[b+O+1]-=1
s=0;best=-1;res=[]
for i in range(2*O+2):
    s+=D[i]
    if s>best:best=s;res=[i-O]
    elif s==best:res.append(i-O)
print(*res)
