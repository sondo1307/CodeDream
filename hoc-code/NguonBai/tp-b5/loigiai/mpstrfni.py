import sys
lines = sys.stdin.read().split('\n')
s = lines[0].strip()
s1 = lines[1].strip() if len(lines) > 1 else ''
k = s.find("code")
if k == -1:
    print(s)
else:
    print(s[:k + 4] + s1 + s[k + 4:])
