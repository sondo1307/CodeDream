import sys,math
a,b,c,d,e,f=map(int,sys.stdin.read().split())
t1=sorted([a,b,c]); t2=sorted([d,e,f])
def ok(t): return t[0]+t[1]>t[2]
res=None
if t1==t2 and ok(t1):
    if t1[0]==t1[1]: x,y=t1[0],t1[2]
    elif t1[1]==t1[2]: x,y=t1[1],t1[0]
    else: x=None
    if x is not None:
        res=y*math.sqrt(x*x-y*y/4.0)
print("%.2f"%res if res is not None else -1)
