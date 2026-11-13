import sys
a,b,c,d,e,f=map(int,sys.stdin.read().split())
t1=sorted([a,b,c]); t2=sorted([d,e,f])
if t1==t2 and t1[0]**2+t1[1]**2==t1[2]**2:
    print("%.2f"%(t1[0]*t1[1]))
else:
    print(-1)
