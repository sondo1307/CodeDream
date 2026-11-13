import sys
s,t=sys.stdin.read().split()[:2]
print(sum(1 for i in range(len(s)-len(t)+1) if s.startswith(t,i)))
