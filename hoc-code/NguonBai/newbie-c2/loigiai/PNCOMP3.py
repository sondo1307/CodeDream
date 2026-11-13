import sys
s1,v1,s2,v2=map(int,sys.stdin.read().split())
print('YES' if s1*v2<s2*v1 else 'NO')
