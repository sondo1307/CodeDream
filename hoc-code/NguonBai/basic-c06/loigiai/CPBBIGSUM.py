import sys
sys.set_int_max_str_digits(0)
t, h = map(int, sys.stdin.read().split())
print((t + h) // 2)
print((t - h) // 2)
