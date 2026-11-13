import sys
a,b,c=sys.stdin.read().split()
a=float(a);b=float(b)
r={'+':a+b,'-':a-b,'*':a*b,'/':a/b}[c]
print('%.2f'%r)
