import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);x=abs(int(d[1]));s=abs(sum(map(int,d[2:])))
print(0 if s==0 else -(-s//x))
