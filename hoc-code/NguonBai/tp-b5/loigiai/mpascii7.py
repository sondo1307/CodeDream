c = input().strip()
n = int(input())
k = (ord(c) - ord('a') + n) % 26
print(chr(ord('A') + k))
