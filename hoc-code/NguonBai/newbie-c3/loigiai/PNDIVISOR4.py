import sys
m,n=map(int,sys.stdin.read().split())
sys.stdout.write(' '.join(str(x) for x in range(n,m-1,-1) if x%2==0 and x%6)+'\n')
