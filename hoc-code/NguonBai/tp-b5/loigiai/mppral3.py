ch = input().strip()
res = []
for i in range(ord('a'), ord(ch) + 1):
    res.append(chr(i))
for i in range(ord('Z'), ord(ch.upper()), -1):
    res.append(chr(i))
print(' '.join(res))
