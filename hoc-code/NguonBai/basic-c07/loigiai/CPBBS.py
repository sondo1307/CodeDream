import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);x=int(d[1])
a=set(map(int,d[2:2+n]));print(1 if x in a else 0)
