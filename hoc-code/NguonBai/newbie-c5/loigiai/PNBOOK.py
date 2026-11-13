import sys
d=sys.stdin.buffer.read().split();n=int(d[0])
print(' '.join(map(str,sorted(set(map(int,d[1:1+n]))))))
