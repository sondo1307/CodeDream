import sys
from collections import Counter
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:1+n]))
    cnt=Counter(a);vals=sorted(cnt);dp={}
    best=0
    for k,v in enumerate(vals):
        b=1
        for u in vals[:k]:
            w=v-u
            if w<u: break
            if w in cnt and (w!=u or cnt[u]>=2):
                c=max(dp[u],dp[w])+1
                if c>b:b=c
        dp[v]=b
        if b>best:best=b
    print(best)
main()
