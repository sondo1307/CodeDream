import sys,math
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0])
    pts=[(int(d[1+2*i]),int(d[2+2*i])) for i in range(n+2)]
    def D(i,j):
        dx=pts[i][0]-pts[j][0];dy=pts[i][1]-pts[j][1];return math.sqrt(dx*dx+dy*dy)
    INF=float('inf')
    cur={1:0.0};ci=0  # robot at ci, other at key
    for k in range(2,n+2):
        nx={};dik=D(ci,k)
        for j,c in cur.items():
            v=c+dik
            if v<nx.get(j,INF):nx[j]=v
            v=c+D(j,k)
            if v<nx.get(ci,INF):nx[ci]=v
        cur=nx;ci=k
    print(int(math.floor(min(cur.values())+1e-9)))
main()
