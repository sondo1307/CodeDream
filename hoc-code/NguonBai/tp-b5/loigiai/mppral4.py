ch = input().strip()
res = []
for i in range(ord('A'), ord(ch) + 1):
    res.append(chr(i))
print(', '.join(res))
