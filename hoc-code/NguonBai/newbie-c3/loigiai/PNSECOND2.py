import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);s=sorted(set(map(int,d[1:1+n])))
print(s[1],s[-2])
