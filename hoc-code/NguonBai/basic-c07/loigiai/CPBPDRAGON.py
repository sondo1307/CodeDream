import sys
def main():
    d=sys.stdin.buffer.read().split();t=int(d[0]);p=1;out=[]
    for _ in range(t):
        n=int(d[p]);h=int(d[p+1]);p+=2
        a=list(map(int,d[p:p+n]));p+=n
        g=[a[i+1]-a[i] for i in range(n-1)]
        lo,hi=1,h
        while lo<hi:
            mid=(lo+hi)//2
            if sum(min(x,mid) for x in g)+mid>=h: hi=mid
            else: lo=mid+1
        out.append(lo)
    print("\n".join(map(str,out)))
main()
