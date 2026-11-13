import sys
s=sys.stdin.readline().rstrip('\r\n')
a=s.count('a');b=s.count('b');c=s.count('c')
print(a,b,c,len(s)-a-b-c)
