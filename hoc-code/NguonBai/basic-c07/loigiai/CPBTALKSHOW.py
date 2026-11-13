import sys
from math import gcd
def main():
    d=sys.stdin.buffer.read().split();q=int(d[0]);p=1;out=[]
    for _ in range(q):
        n=int(d[p]);p+=1
        pr=sorted(map(int,d[p:p+n]),reverse=True);p+=n
        x,a,y,b=int(d[p]),int(d[p+1]),int(d[p+2]),int(d[p+3]);k=int(d[p+4]);p+=5
        if x<y: x,a,y,b=y,b,x,a
        l=a*b//gcd(a,b)
        pre=[0]
        for v in pr: pre.append(pre[-1]+v)
        def val(m):
            c=m//l;c1=m//a-c;c2=m//b-c
            return pre[c]*(x+y)+(pre[c+c1]-pre[c])*x+(pre[c+c1+c2]-pre[c+c1])*y
        if val(n)<100*k: out.append(-1);continue
        lo,hi=1,n
        while lo<hi:
            mid=(lo+hi)//2
            if val(mid)>=100*k: hi=mid
            else: lo=mid+1
        out.append(lo)
    print("\n".join(map(str,out)))
main()
