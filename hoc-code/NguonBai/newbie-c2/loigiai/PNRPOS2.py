import sys
d=list(map(int,sys.stdin.buffer.read().split()))
x1,y1,a1,x2,y2,a2=d[:6]
def ins(x1,y1,a1,x2,y2,a2):return x1<=x2 and y1<=y2 and x2+a2<=x1+a1 and y2+a2<=y1+a1
if (x1,y1,a1)==(x2,y2,a2):print(1)
elif ins(x1,y1,a1,x2,y2,a2) or ins(x2,y2,a2,x1,y1,a1):print(2)
elif min(x1+a1,x2+a2)>max(x1,x2) and min(y1+a1,y2+a2)>max(y1,y2):print(3)
else:print(4)
