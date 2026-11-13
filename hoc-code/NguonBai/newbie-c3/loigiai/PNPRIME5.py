import sys
def ip(n):
    if n<2: return False
    for p in (2,3,5,7,11,13,17,19,23,29,31,37):
        if n%p==0: return n==p
    d=n-1;s=0
    while d%2==0: d//=2;s+=1
    for a in (2,3,5,7,11,13,17,19,23,29,31,37):
        x=pow(a,d,n)
        if x==1 or x==n-1: continue
        for _ in range(s-1):
            x=x*x%n
            if x==n-1: break
        else: return False
    return True

d=sys.stdin.buffer.read().split();n=int(d[0]);m=int(d[1])
print("\n".join("YES" if (x:=int(t))>0 and n%x==0 and ip(x) else "NO" for t in d[2:2+m]))
