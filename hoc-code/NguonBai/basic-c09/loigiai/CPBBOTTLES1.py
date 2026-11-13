import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:1+n]))
# f0: last not taken, f1: last taken single, f2: last two taken
f0,f1,f2=0,-10**18,-10**18
for x in a:f0,f1,f2=max(f0,f1,f2),f0+x,f1+x
print(max(f0,f1,f2))
