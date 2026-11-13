import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);mn={};s=0;best=None
for x in map(int,d[1:1+n]):
    v=mn.get(x)
    if v is None or s<v: mn[x]=s
    s+=x
    c=s-mn[x]
    if best is None or c>best:best=c
print(best)
