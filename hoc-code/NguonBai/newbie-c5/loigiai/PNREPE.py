import sys
d=sys.stdin.buffer.read().split();n=int(d[0])
print(' '.join(map(str,dict.fromkeys(map(int,d[1:1+n])))))
