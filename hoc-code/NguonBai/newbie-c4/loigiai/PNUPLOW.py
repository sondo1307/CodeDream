import sys
s=sys.stdin.readline().rstrip('\r\n')
i,j=map(int,sys.stdin.readline().split())
print(s[:i-1]+s[i-1:j].swapcase()+s[j:])
