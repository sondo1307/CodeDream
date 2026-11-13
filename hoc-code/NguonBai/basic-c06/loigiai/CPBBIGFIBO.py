import sys
sys.set_int_max_str_digits(0)
n = int(sys.stdin.read())
a, b = 0, 1
for _ in range(n - 1):
    a, b = b, a + b
print(a)
