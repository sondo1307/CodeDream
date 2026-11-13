import sys
s=sys.stdin.readline().strip(); n=len(s)
sys.stdout.write(''.join(s[i:j]+'\n' for i in range(n) for j in range(i+1,n+1)))
