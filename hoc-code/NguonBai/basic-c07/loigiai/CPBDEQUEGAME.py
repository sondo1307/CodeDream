import sys
def main():
    d=sys.stdin.buffer.read().split();p=0
    t=int(d[p]);p+=1;out=[]
    for _ in range(t):
        n=int(d[p]);s=int(d[p+1]);p+=2
        a=d[p:p+n];p+=n
        best=-1;l=0;cur=0
        for r in range(n):
            if a[r]==b'1':cur+=1
            while cur>s:
                if a[l]==b'1':cur-=1
                l+=1
            if cur==s and r-l+1>best:best=r-l+1
        out.append(str(n-best) if best>=0 else '-1')
    print('\n'.join(out))
main()
