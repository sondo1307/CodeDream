c = input().strip()
if 'a' <= c <= 'z':
    print(ord(c) - ord('a'))
else:
    print(ord(c) - ord('A'))
