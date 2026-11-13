import sys
def main():
    d=sys.stdin.read().split();n=int(d[0]);g=d[1:1+n]
    P=[[0]*(n+1) for _ in range(n+1)]
    for i in range(1,n+1):
        s=0;row=P[i];up=P[i-1];gi=g[i-1]
        for j in range(1,n+1):
            s+=gi[j-1]=='#';row[j]=up[j]+s
    tot=P[n][n];best=-1;bu=bv=0
    for u in range(1,n):
        Pu=P[u]
        for v in range(1,n):
            a=Pu[v];b=Pu[n]-a;c=P[n][v]-a;e=tot-a-b-c
            m=min(a,b,c,e)
            if m>=best:best=m;bu=u;bv=v
    print(best);print('R',bu);print('C',bv)
main()
