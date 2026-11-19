import sys
lines = sys.stdin.read().split('\n')
n = int(lines[0])
hople = boqua = thu = chi = 0
for i in range(1, n + 1):
    line = lines[i].rstrip('\r') if i < len(lines) else ''
    parts = line.split('|')
    ok = False
    if len(parts) == 4:
        try:
            int(parts[0])
            tien = int(parts[3])
            ok = parts[1] in ('THU', 'CHI') and tien > 0
        except ValueError:
            ok = False
    if ok:
        hople += 1
        if parts[1] == 'THU':
            thu += tien
        else:
            chi += tien
    else:
        boqua += 1
print('Hop le:', hople)
print('Bo qua:', boqua)
print('Tong thu:', thu)
print('Tong chi:', chi)
