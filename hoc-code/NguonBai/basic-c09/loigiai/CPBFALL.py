import sys
def main():
    d=sys.stdin.buffer.read().split()
    n,X,Y,M=int(d[0]),int(d[1]),int(d[2]),int(d[3])
    P=[(int(d[4+3*i]),int(d[5+3*i]),int(d[6+3*i])) for i in range(n)]
    INF=float('inf')
    def below(x,h):
        bj=-1;bh=0
        for j,(a,b,hh) in enumerate(P):
            if hh<h and a<=x<=b and hh>bh: bj=j;bh=hh
        return bj
    order=sorted(range(n),key=lambda i:P[i][2])
    f=[[INF,INF] for _ in range(n)];nx=[[None,None] for _ in range(n)]
    def go(x,h,j):
        # cost from point (x,h) falling, landing on plank j (or ground if -1)
        if j<0: return (0,None) if h<=M else (INF,None)
        a,b,hh=P[j]
        if h-hh>M: return (INF,None)
        c0=x-a+f[j][0];c1=b-x+f[j][1]
        return (c0,0) if c0<=c1 else (c1,1)
    for i in order:
        a,b,h=P[i]
        for s,x in ((0,a),(1,b)):
            j=below(x,h);c,dr=go(x,h,j)
            f[i][s]=c;nx[i][s]=(j,dr)
    j=below(X,Y);c,dr=go(X,Y,j)
    out=[str(Y+c)]
    while j>=0:
        out.append('%d %d'%(j+1,dr))
        j,dr=nx[j][dr]
    print('\n'.join(out))
main()
