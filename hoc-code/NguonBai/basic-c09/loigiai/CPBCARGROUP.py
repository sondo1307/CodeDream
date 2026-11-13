import sys
def main():
    d=sys.stdin.buffer.read().split();n,P,L=int(d[0]),int(d[1]),int(d[2])
    w=[int(d[3+2*i]) for i in range(n)];v=[int(d[4+2*i]) for i in range(n)]
    INF=float('inf');dp=[INF]*(n+1);dp[0]=0.0;fr=[0]*(n+1)
    for i in range(1,n+1):
        s=0;mv=10**9;j=i
        while j>=1:
            s+=w[j-1]
            if s>P:break
            if v[j-1]<mv:mv=v[j-1]
            c=dp[j-1]+L/mv
            if c<dp[i]+1e-9:dp[i]=c;fr[i]=j
            j-=1
    st=[];i=n
    while i>0: st.append(fr[i]);i=fr[i]-1
    print('%.2f'%dp[n]);print(' '.join(map(str,reversed(st))))
main()
