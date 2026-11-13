import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:1+n]))
mn=a[0];best=None
for x in a[1:]:
    v=x-mn
    if best is None or v>best:best=v
    if x<mn:mn=x
print(best if best is not None else 0)
