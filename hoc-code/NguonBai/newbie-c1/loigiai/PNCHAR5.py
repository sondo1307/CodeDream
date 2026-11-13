c, n = input().split()
print(chr((ord(c) - 97 + int(n)) % 26 + 65))
