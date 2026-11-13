import sys
def main():
    d=sys.stdin.buffer.read().split()
    n=int(d[0]);m=int(d[1])
    a=[int(x) for x in d[2:2+n]]
    k=[0]+[int(x) for x in d[2+n:2+n+m]]
    S=sum(k)
    cnt=[0]*(m+1);need=m;l=0;best=-1
    for r in range(n):
        x=a[r];cnt[x]+=1
        if cnt[x]==k[x]:need-=1
        while need==0:
            v=r-l+1-S
            if best<0 or v<best:best=v
            y=a[l];cnt[y]-=1
            if cnt[y]==k[y]-1:need+=1
            l+=1
    print(best)
main()
