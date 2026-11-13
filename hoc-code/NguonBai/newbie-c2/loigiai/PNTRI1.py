import sys
a,b,c=map(int,sys.stdin.read().split())
print('YES' if a+b>c and a+c>b and b+c>a else 'NO')
