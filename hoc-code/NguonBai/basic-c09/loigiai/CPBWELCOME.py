import sys
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0])
    g=sorted((int(d[1+3*i]),int(d[2+3*i]),int(d[3+3*i])) for i in range(n))
    NEG=-1;dp=[NEG]*n;best=0
    for i,(t,s,p) in enumerate(g):
        b=p if s<=t else NEG
        for j in range(i):
            if dp[j]>=0:
                tj,sj,_=g[j]
                if abs(s-sj)<=t-tj and dp[j]+p>b:b=dp[j]+p
        dp[i]=b
        if b>best:best=b
    print(best)
main()
