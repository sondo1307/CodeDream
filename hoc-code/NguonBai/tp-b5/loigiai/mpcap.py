s = input().rstrip('\r\n')
dem = 0
for c in s:
    if c.islower():
        dem += 1
print(dem)
print(s.upper())
