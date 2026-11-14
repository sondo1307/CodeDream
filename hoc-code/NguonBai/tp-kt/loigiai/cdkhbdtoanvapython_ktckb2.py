import sys
d = sys.stdin.read().split()
n = int(d[0]); g = int(d[1])
if n <= 0 or n > 120:
    print(0)
elif n < 16:
    print(1)
elif (g == 0 and n <= 65) or (g == 1 and n <= 60):
    print(2)
else:
    print(3)
