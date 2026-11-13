import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);s=0
for x in map(int,d[1:1+n]):
    if x==0: break
    s+=x
print(s)
