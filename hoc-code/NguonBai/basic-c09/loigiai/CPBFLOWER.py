import sys
def main():
    d=sys.stdin.buffer.read().split();f=int(d[0]);V=int(d[1])
    A=[[int(d[2+i*V+j]) for j in range(V)] for i in range(f)]
    NEG=-10**9
    # dp[i][j]: max for first i flowers using first j vases
    dp=[[0]*(V+1)]+[[NEG]*(V+1) for _ in range(f)]
    for i in range(1,f+1):
        r=A[i-1];pr=dp[i-1];cr=dp[i]
        for j in range(i,V+1):
            a=cr[j-1];b=pr[j-1]+r[j-1]
            cr[j]=a if a>=b else b
    res=[0]*f;j=V
    for i in range(f,0,-1):
        while dp[i][j]!=dp[i-1][j-1]+A[i-1][j-1]: j-=1
        res[i-1]=j;j-=1
    print(dp[f][V]);print(' '.join(map(str,res)))
main()
