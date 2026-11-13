import sys
a,b,c=map(int,sys.stdin.read().split())
print(1 if a==b==c else (2 if a==b or b==c or a==c else 3))
