import sys
s=sys.stdin.readline().strip(); n=len(s)
print("YES" if n>0 and n%2==0 and set(s[:n//2])==set(s[n//2:]) else "NO")
