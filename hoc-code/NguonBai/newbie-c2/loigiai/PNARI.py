import sys
a,b,c=map(int,sys.stdin.read().split())
if b-a==c-b: print(c+c-b)
elif b*b==a*c:
    print(c*c//b if c*c%b==0 else c*c/b)
else: print(-1)
