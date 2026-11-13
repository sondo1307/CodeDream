import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=d[1:1+n]
x=int(d[1+n])
lo=hi=x;c1=c2=0
for v in map(int,a):
    if v<lo: lo=v;c1+=1
    elif v>hi: hi=v;c2+=1
print(c1,c2)
