import sys
s=sys.stdin.read().strip()
c=s[0] if s else ' '
if c.isascii() and c.isalpha(): print("Letter")
elif c.isascii() and c.isdigit(): print("Number")
else: print("Special")
