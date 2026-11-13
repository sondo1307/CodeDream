import sys
s=sys.stdin.readline().rstrip('\r\n'); n=len(s)
print('\n'.join([s[:i] for i in range(1,n+1)]+[s[:i] for i in range(n-1,0,-1)]))
