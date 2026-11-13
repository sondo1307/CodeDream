import sys
a,b,c,d=map(int,sys.stdin.read().split())
p=lambda x,y: x**y if y>=0 else int(x**y)
print(p(a,b)+p(c,d))
