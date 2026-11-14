import sys
h = int(sys.stdin.read().split()[0])
if h < 12:
    print('Morning')
elif h < 18:
    print('Afternoon')
else:
    print('Evening')
