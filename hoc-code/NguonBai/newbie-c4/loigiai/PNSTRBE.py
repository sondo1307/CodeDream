import sys
s=sys.stdin.readline().strip()
ok=all((('a'<=c<='z') if p%2==0 else ('A'<=c<='Z')) for p,c in enumerate(s))
print("YES" if ok else "NO")
