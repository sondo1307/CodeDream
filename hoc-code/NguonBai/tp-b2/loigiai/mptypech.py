import sys
s = sys.stdin.read()
s = s.strip('\r\n')
ch = s[0] if s else ' '
if ch.isdigit():
    print("Number")
elif ch.isalpha():
    print("Letter")
else:
    print("Special")
