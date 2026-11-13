import sys
d=sys.stdin.buffer.read().split();n,q=int(d[0]),int(d[1])
p=[0]*(n+1)
for i in range(n):p[i+1]=p[i]+int(d[2+i])
o=[];b=2+n
for t in range(q):
    l=int(d[b+2*t]);r=int(d[b+2*t+1])
    if l>r:l,r=r,l
    o.append(p[r]-p[l-1])
sys.stdout.write('\n'.join(map(str,o))+'\n')
