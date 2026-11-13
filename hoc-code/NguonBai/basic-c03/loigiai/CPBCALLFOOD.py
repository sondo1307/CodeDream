import sys
def main():
    d=sys.stdin.buffer.read().split(); n=int(d[0])
    A=list(map(int,d[1:1+2*n:2])); B=list(map(int,d[2:2+2*n:2]))
    idx=sorted(range(n),key=B.__getitem__)
    a=[A[i] for i in idx]; b=[B[i] for i in idx]
    suf=[0]*(n+1); suf[n]=1<<62
    for i in range(n-1,-1,-1): suf[i]=min(suf[i+1],a[i])
    out=[]; pre=0; md=1<<62
    for k in range(1,n+1):
        # case1: j among first k
        md=min(md,a[k-1]-b[k-1])
        c1=pre+b[k-1]+md
        c2=pre+suf[k-1]
        out.append(min(c1,c2)); pre+=b[k-1]
    sys.stdout.write('\n'.join(map(str,out))+'\n')
main()
