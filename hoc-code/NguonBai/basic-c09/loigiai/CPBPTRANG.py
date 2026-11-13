import sys
def main():
    d=sys.stdin.buffer.read().split();n,L=int(d[0]),int(d[1]);w=[int(x) for x in d[2:2+n]]
    def feas(P):
        lo=L-P;f=[False]*(n+1);f[n]=True
        for i in range(n-1,-1,-1):
            s=0;j=i
            while j<n:
                s+=w[j]
                if s>L:break
                if s>=lo and f[j+1]:f[i]=True;break
                j+=1
        return f
    lo,hi=0,L
    while lo<hi:
        mid=(lo+hi)//2
        if feas(mid)[0]:hi=mid
        else:lo=mid+1
    P=lo;f=feas(P);lines=[];i=0;mn=L-P
    while i<n:
        s=0;j=i
        while True:
            s+=w[j]
            if s>=mn and f[j+1]:break
            j+=1
        lines.append(' '.join(str(x+1) for x in range(i,j+1)));i=j+1
    print(P,len(lines));print('\n'.join(lines))
main()
