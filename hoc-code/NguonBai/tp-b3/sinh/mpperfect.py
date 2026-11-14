import random, sys
# Sinh 15 test: cac gia tri bien + ngau nhien
VALS = [1, 2, 6, 28, 496, 8128, 33550336, 12, 945, 1000000000, 999999937, 999999999, 33550337, 'r:1:1000000', 'r:1:1000000000']
random.seed(int(sys.argv[1]) if len(sys.argv) > 1 else 0)
for v in VALS:
    if isinstance(v, str):
        _, lo, hi = v.split(':')
        v = random.randint(int(lo), int(hi))
    print(v)
