import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=list(map(int,d[1:1+n]));b=list(map(int,d[1+n:1+2*n]))
pa=None;c=None;o=[]
for k in range(n):
    pa=a[k] if pa is None else max(pa,a[k])
    v=pa+b[k];c=v if c is None else max(c,v);o.append(str(c))
print(" ".join(o))
