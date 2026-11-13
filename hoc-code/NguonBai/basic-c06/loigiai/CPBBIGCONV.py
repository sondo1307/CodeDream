import sys
sys.set_int_max_str_digits(0)
d = sys.stdin.read().split()
s, a, b = d[0], int(d[1]), int(d[2])
x = int(s, a)
D = '0123456789ABCDEF'
if x == 0: print(0)
else:
    r = []
    while x: r.append(D[x % b]); x //= b
    print(''.join(reversed(r)))
