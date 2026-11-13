import sys
d=sys.stdin.buffer.read().split();n,q=int(d[0]),int(d[1])
c=[[0]*(n+1) for _ in range(4)]
for i in range(n):
    v=int(d[2+i])
    for k in (1,2,3):c[k][i+1]=c[k][i]
    c[v][i+1]+=1
o=[];b=2+n
for t in range(q):
    l=int(d[b+2*t]);r=int(d[b+2*t+1])
    if l>r:l,r=r,l
    o.append('%d %d %d'%(c[1][r]-c[1][l-1],c[2][r]-c[2][l-1],c[3][r]-c[3][l-1]))
sys.stdout.write('\n'.join(o)+'\n')
