import sys
n = int(sys.stdin.read().split()[0])
h = n // 3600
m = n % 3600 // 60
s = n % 60
print('{:02d}:{:02d}:{:02d}'.format(h, m, s))
