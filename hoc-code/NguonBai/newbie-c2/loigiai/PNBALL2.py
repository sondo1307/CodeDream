import sys
n=int(sys.stdin.read())
print('ORANGE' if (n-1)//2%2==0 else 'GREEN')
