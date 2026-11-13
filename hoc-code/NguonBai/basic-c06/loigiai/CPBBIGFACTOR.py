import sys
sys.set_int_max_str_digits(0)
n = int(sys.stdin.read())
r = 1
for i in range(2, n + 1):
    r *= i
print(r)
