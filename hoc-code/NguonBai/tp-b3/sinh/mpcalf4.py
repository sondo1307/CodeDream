import random, sys
# Sinh 15 test: cac gia tri bien + ngau nhien
VALS = [3, 4, 5, 6, 10, 100, 1000, 1817, 1818, 99999, 100000, 54321, 'r:3:100000', 'r:3:100000', 'r:3:100']
random.seed(int(sys.argv[1]) if len(sys.argv) > 1 else 0)
for v in VALS:
    if isinstance(v, str):
        _, lo, hi = v.split(':')
        v = random.randint(int(lo), int(hi))
    print(v)
