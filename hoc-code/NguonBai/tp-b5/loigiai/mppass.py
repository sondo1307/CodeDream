import sys
s = sys.stdin.readline().rstrip("\r\n")
if " " in s or len(s) < 5:
    print("Invalid")
elif len(s) >= 8 and any(c.islower() for c in s) and any(c.isupper() for c in s) and any(c.isdigit() for c in s):
    print("Strong")
else:
    print("Weak")
