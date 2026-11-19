import sys
data = sys.stdin.readline().rstrip('\r\n')
try:
    x = int(data)
except ValueError:
    print('Khong phai so')
else:
    print('Hop le' if x > 0 else 'Phai lon hon 0')
