import sys
x,y=map(int,sys.stdin.read().split())
leap=(y%4==0 and y%100!=0) or y%400==0
print([31,29 if leap else 28,31,30,31,30,31,31,30,31,30,31][x-1])
