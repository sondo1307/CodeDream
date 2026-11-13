import sys
sys.set_int_max_str_digits(0)
n, m = map(int, sys.stdin.read().split())
print(str(2 ** n + 3 ** m)[0])
