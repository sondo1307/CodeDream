import sys
def main():
    L=sys.stdin.read().split()
    s,r0,r1=L[0],L[1],L[2]
    rows=(r0,r1);n=len(r0)
    # f[r][p]: ways having matched s[0..k] ending at row r position p
    f=[[1 if rows[r][p]==s[0] else 0 for p in range(n)] for r in range(2)]
    for k in range(1,len(s)):
        g=[[0]*n for _ in range(2)]
        for r in range(2):
            src=f[1-r];acc=0
            for p in range(n):
                if rows[r][p]==s[k]: g[r][p]=acc
                acc+=src[p]
        f=g
    print(sum(f[0])+sum(f[1]))
main()
