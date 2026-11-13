import sys
def main():
    n=int(sys.stdin.read().split()[0])
    ways=[1]+[0]*n;INF=10**9;dp=[0]+[INF]*n
    for j in range(1,21):
        c=j*j
        for s in range(c,n+1):
            ways[s]+=ways[s-c]
            if dp[s-c]+1<dp[s]:dp[s]=dp[s-c]+1
    cnt=[0]*21;s=n
    while s:
        for j in range(1,21):
            if j*j<=s and dp[s-j*j]+1==dp[s]: cnt[j]+=1;s-=j*j;break
    out=[str(ways[n]),str(dp[n])]
    for j in range(1,21):
        if cnt[j]: out.append('%d %d'%(cnt[j],j))
    print('\n'.join(out))
main()
