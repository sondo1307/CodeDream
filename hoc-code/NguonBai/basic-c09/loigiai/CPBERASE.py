import sys
def main():
    d=sys.stdin.buffer.read().split();m=int(d[0]);seg=[]
    for i in range(m):
        s,e=int(d[1+2*i]),int(d[2+2*i])
        if s>e:s,e=e,s
        seg.append((e,s))
    seg.sort()
    ln=[1]*m;wy=[1]*m
    for i in range(m):
        ei,si=seg[i]
        for j in range(i):
            if seg[j][0]<=si:
                if ln[j]+1>ln[i]:ln[i]=ln[j]+1;wy[i]=wy[j]
                elif ln[j]+1==ln[i]:wy[i]+=wy[j]
    b=max(ln);k=sum(wy[i] for i in range(m) if ln[i]==b)
    print(m-b,k)
main()
