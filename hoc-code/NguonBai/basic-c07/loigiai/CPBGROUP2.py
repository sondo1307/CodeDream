import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);h=int(d[1])
a=sorted(map(int,d[2:2+n]));g=0;s=None
for v in a:
    if s is None or v-s>h: g+=1;s=v
print(g)
