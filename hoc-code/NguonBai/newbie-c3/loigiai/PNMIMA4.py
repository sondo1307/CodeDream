import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=list(map(int,d[1:1+n]))
mn=min(a);mx=max(a)
print(n-a[::-1].index(mn),a.index(mx)+1)
