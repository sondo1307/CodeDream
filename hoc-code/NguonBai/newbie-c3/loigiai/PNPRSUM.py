import sys
n=int(sys.stdin.read().split()[0])
sys.stdout.write(' '.join(str(i*(i+1)//2) for i in range(1,n+1))+'\n')
