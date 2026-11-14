c = input().strip()
x = int(input())
p = (ord(c) - ord('a') - x) % 26
p = 25 - p
p = (p + x) % 26
print(chr(ord('a') + p))
