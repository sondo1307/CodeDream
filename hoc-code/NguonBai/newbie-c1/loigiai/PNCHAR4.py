c = input().strip()[0]
print(chr((ord(c) - 65 - 1) % 26 + 97))
