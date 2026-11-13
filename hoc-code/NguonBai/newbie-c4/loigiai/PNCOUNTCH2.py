import sys
s=sys.stdin.readline().rstrip('\r\n')
print(sum(ch.isupper() for ch in s if ch.isascii()),sum(ch.islower() for ch in s if ch.isascii()),sum(ch.isdigit() for ch in s if ch.isascii()))
