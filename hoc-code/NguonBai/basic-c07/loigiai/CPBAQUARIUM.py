import sys
from bisect import bisect_left
def main():
    d=sys.stdin.buffer.read().split();t=int(d[0]);p=1;out=[]
    for _ in range(t):
        n=int(d[p]);x=int(d[p+1]);p+=2
        a=sorted(map(int,d[p:p+n]));p+=n
        pre=[0]
        for v in a: pre.append(pre[-1]+v)
        lo,hi=1,a[0]+x
        while lo<hi:
            mid=(lo+hi+1)//2
            c=bisect_left(a,mid)
            if c*mid-pre[c]<=x: lo=mid
            else: hi=mid-1
        out.append(lo)
    print("\n".join(map(str,out)))
main()
