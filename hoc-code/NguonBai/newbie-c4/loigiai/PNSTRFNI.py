import sys
s,s1=sys.stdin.read().split()[:2]
p=s.find("code")
if p>=0: s=s[:p+4]+s1+s[p+4:]
print(s)
