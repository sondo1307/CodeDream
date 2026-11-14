ch = input().strip().lower()
res = []
for i in range(ord('z'), ord(ch) - 1, -1):
    res.append(chr(i))
print('-'.join(res))
