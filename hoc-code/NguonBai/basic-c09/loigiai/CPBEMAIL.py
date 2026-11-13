import sys
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);a=d[1:1+n]
    f=[[0]*(n+1) for _ in range(n+1)]
    for l in range(n-1,-1,-1):
        for r in range(l,n):
            b=1+(f[l+1][r] if l+1<=r else 0)
            for k in range(l+1,r+1):
                if a[k]==a[l]:
                    c=(f[l+1][k-1] if l+1<=k-1 else 0)+f[k][r]
                    if c<b:b=c
            f[l][r]=b
    print(f[0][n-1])
main()
