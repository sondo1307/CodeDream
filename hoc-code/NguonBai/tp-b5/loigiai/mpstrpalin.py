import sys
s = sys.stdin.readline().rstrip("\r\n")
print("YES" if s == s[::-1] else "NO")
