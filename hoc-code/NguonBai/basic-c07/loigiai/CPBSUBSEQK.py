import sys
def main():
    d=sys.stdin.buffer.read().split()
    n=int(d[0]);m=int(d[1]);k=int(d[2])
    a=[int(x)+m for x in d[3:3+n]]
    cnt=[0]*(2*m+1);l=0;best=0
    for r in range(n):
        cnt[a[r]]+=1
        while cnt[a[r]]>k:
            cnt[a[l]]-=1;l+=1
        if r-l+1>best:best=r-l+1
    print(best)
main()
