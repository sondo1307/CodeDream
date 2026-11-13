import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=d[1:1+n]
a=list(map(int,a))
mn=min(a);mx=max(a)
print(mn,mx)
print(' '.join(str(i+1) for i,v in enumerate(a) if v==mn))
print(' '.join(str(i+1) for i,v in enumerate(a) if v==mx))
