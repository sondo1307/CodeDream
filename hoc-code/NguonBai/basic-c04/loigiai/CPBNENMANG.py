import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:1+n]))
r={v:i+1 for i,v in enumerate(sorted(set(a)))}
print(' '.join(str(r[v]) for v in a))
