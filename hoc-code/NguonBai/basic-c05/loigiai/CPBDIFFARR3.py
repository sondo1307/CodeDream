import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);q1=int(d[1]);q2=int(d[2]);p=3
D=[[0]*(n+3),[0]*(n+3)]  # D[0]: chan, D[1]: le; step 2
for _ in range(q1):
    t=d[p];l=int(d[p+1]);r=int(d[p+2]);x=int(d[p+3]);p+=4
    par=0 if t==b'1' else 1
    if l%2!=par:l+=1
    if r%2!=par:r-=1
    if l>r:continue
    D[par][l]+=x;D[par][r+2]-=x
a=[0]*(n+1)
for i in range(1,n+1):
    par=i%2
    if i>=2:D[par][i]+=D[par][i-2]
    a[i]=D[par][i]
P=[0]*(n+1)
for i in range(1,n+1):P[i]=P[i-1]+a[i]
o=[]
for _ in range(q2):
    l=int(d[p]);r=int(d[p+1]);p+=2;o.append(P[r]-P[l-1])
print('\n'.join(map(str,o)))
