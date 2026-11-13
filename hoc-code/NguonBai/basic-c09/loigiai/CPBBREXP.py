import sys
from functools import lru_cache
def main():
    s=''.join(sys.stdin.read().split());n=len(s)
    OP={'(':')','[':']','{':'}'};CL={v:k for k,v in OP.items()}
    sys.setrecursionlimit(10000)
    INF=10**9
    dp=[[0]*(n+1) for _ in range(n+1)]
    for ln in range(1,n+1):
        for i in range(n-ln+1):
            j=i+ln;c=s[i];b=INF
            for k in range(i,j):
                if s[k] in CL:
                    v=1+dp[i][k]+dp[k+1][j]
                    if v<b:b=v
            if c in OP:
                for k in range(i+1,j+1):
                    v=1+dp[i+1][k]+dp[k][j]
                    if v<b:b=v
                    if k<j and s[k]==OP[c]:
                        v=dp[i+1][k]+dp[k+1][j]
                        if v<b:b=v
            dp[i][j]=b
    best=[[None]*(n+1) for _ in range(n+1)]
    for i in range(n+1): best[i][i]=''
    for ln in range(1,n+1):
        for i in range(n-ln+1):
            j=i+ln;c=s[i];t=dp[i][j];r=None
            # inserted opener before s[i], matched with existing closer s[k]
            for k in range(i,j):
                if s[k] in CL and 1+dp[i][k]+dp[k+1][j]==t:
                    cand=CL[s[k]]+best[i][k]+s[k]+best[k+1][j]
                    if r is None or cand<r:r=cand
            if c in OP:
                for k in range(i+1,j+1):
                    if 1+dp[i+1][k]+dp[k][j]==t:
                        cand=c+best[i+1][k]+OP[c]+best[k][j]
                        if r is None or cand<r:r=cand
                    if k<j and s[k]==OP[c] and dp[i+1][k]+dp[k+1][j]==t:
                        cand=c+best[i+1][k]+s[k]+best[k+1][j]
                        if r is None or cand<r:r=cand
            best[i][j]=r
    print(dp[0][n]);print(best[0][n])
main()
