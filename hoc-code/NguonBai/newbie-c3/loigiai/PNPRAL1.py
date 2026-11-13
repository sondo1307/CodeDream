import sys
c=sys.stdin.read().split()[0][0]
k=ord(c)-97
res=[chr(97+i) for i in range(k+1)]+[chr(65+i) for i in range(25,k,-1)]
print(*res)
