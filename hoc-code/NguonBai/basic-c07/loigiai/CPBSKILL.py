import sys
def main():
    d=sys.stdin.buffer.read().split();n,A,cf,cm,m=map(int,d[:5])
    s=sorted(map(int,d[5:5+n]))
    pre=[0]
    for v in s: pre.append(pre[-1]+v)
    best=-1;p=n;suf=0
    for j in range(n+1):
        if j>0:
            suf+=A-s[n-j]
        if suf>m: break
        rem=m-suf
        if j==n: L=A
        else:
            if p>n-j: p=n-j
            while p>1 and p*s[p-1]-pre[p]>rem: p-=1
            L=min(A,(rem+pre[p])//p)
        val=j*cf+L*cm
        if val>best: best=val
    print(best)
main()
