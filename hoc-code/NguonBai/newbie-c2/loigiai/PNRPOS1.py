import sys
d=list(map(int,sys.stdin.buffer.read().split()))
x1,y1,r1,x2,y2,r2=d[:6]
D=(x1-x2)**2+(y1-y2)**2
if D==0 and r1==r2:print(1)
elif D<=(r1-r2)**2:print(2)
elif D<(r1+r2)**2:print(3)
else:print(4)
