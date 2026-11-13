import sys
m,n=map(int,sys.stdin.read().split())
sys.stdout.write(' '.join(map(str,range(m,n+1,m)))+'\n')
