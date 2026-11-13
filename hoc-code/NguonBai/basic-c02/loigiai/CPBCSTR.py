import sys
s=sys.stdin.readline()
print(len(set(ch.lower() for ch in s if ch.isascii() and ch.isalnum())))
