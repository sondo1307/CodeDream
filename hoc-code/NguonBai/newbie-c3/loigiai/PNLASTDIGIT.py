import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);p=1
for x in d[1:1+n]: p=p*(abs(int(x))%10)%10
print(p)
