import sys
def main():
    n=int(sys.stdin.read().split()[0])
    def ok(k):
        r=n;e=0
        while r>0:
            t=min(k,r);e+=t;r-=t
            r-=r//10
        return 2*e>=n
    lo,hi=1,n
    while lo<hi:
        mid=(lo+hi)//2
        if ok(mid): hi=mid
        else: lo=mid+1
    print(lo)
main()
