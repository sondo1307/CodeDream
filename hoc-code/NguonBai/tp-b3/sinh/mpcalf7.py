import random, sys
# Sinh 15 test: cac gia tri bien + ngau nhien
VALS = [1, 2, 3, 4, 5, 10, 50, 100, 1000, 12345, 100000, 99999, 'r:1:100000', 'r:1:100000', 'r:1:100']
random.seed(int(sys.argv[1]) if len(sys.argv) > 1 else 0)
for v in VALS:
    if isinstance(v, str):
        _, lo, hi = v.split(':')
        v = random.randint(int(lo), int(hi))
    print(v)
