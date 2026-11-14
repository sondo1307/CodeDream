s = input().rstrip('\r\n')
hoa = thuong = so = 0
for c in s:
    if 'A' <= c <= 'Z':
        hoa += 1
    elif 'a' <= c <= 'z':
        thuong += 1
    elif '0' <= c <= '9':
        so += 1
print(hoa, thuong, so)
