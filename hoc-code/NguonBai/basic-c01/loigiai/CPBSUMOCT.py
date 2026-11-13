import sys
a,b=sys.stdin.read().split()
print(format(int(a,8)+int(b,8),'o'))
