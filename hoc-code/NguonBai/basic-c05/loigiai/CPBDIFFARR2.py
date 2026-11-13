import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);m=int(d[1])
a=list(map(int,d[2:2+n]))
for b in d[2+n:2+n+m]:a[int(b)-1]-=1
print(*[x+m for x in a])
