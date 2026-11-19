s = input().strip()
a = s.count('1')
b = 0
prev = '0'
for c in s:
    if c == '1' and prev != '1':
        b += 1
    prev = c
print(f"Moi frame: {a}")
print(f"KEYDOWN: {b}")
