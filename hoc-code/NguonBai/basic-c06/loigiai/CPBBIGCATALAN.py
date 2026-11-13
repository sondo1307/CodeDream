import sys
sys.set_int_max_str_digits(0)
from math import comb
n = int(sys.stdin.read())
print(comb(2 * n, n) // (n + 1))
