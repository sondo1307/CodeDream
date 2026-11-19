import sys
lines = sys.stdin.read().split('\n')
n = int(lines[0])
thu = chi = 0
for i in range(1, n + 1):
    parts = lines[i].split()
    loai, tien = parts[0], int(parts[1])
    if loai == 'THU':
        thu += tien
    else:
        chi += tien
print('Tong thu:', thu)
print('Tong chi:', chi)
print('So du:', thu - chi)
