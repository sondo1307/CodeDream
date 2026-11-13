import sys
def main():
    d=sys.stdin.buffer.read().split()
    T=int(d[0]);n=int(d[1]);a=sorted(map(int,d[2:2+n]));m=int(d[2+n]);b=sorted(map(int,d[3+n:3+n+m]))
    mask=(1<<(T+1))-1
    bs=1;best=[0];pre=[0]
    for x in a:
        bs=(bs|(bs<<x))&mask
        best.append(bs.bit_length()-1);pre.append(pre[-1]+x)
    ans=0;L=0
    for k in range(m+1):
        if k>0: L+=b[k-1]
        if L>T: break
        cap=T-L
        c=0
        for cc in range(n,-1,-1):
            if best[cc]+cap>=pre[cc]: c=cc;break
        ans=max(ans,k+c)
    print(ans)
main()
