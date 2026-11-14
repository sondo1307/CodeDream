a = input().strip()
b = input().strip()
for i in range(ord(a), ord(b) + 1):
    print(chr(i), end=' ')
print()
