import sys
d=sys.stdin.buffer.read().split();n=int(d[0])
print(' '.join(map(str,sorted(map(int,d[1:1+2*n])))))
