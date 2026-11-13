import sys
def main():
    n,k=map(int,sys.stdin.read().split())
    def f(v):
        s=0
        while v: s+=v;v//=k
        return s
    lo,hi=1,n
    while lo<hi:
        mid=(lo+hi)//2
        if f(mid)>=n: hi=mid
        else: lo=mid+1
    print(lo)
main()
