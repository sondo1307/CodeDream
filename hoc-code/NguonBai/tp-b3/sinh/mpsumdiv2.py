import random, sys
# Sinh 15 test: cac gia tri bien + ngau nhien
VALS = [1, 2, 3, 15, 16, 1024, 999999, 1000000, 524288, 720720, 945945, 9, 7, 100, 'r:1:1000000']
random.seed(int(sys.argv[1]) if len(sys.argv) > 1 else 0)
for v in VALS:
    if isinstance(v, str):
        _, lo, hi = v.split(':')
        v = random.randint(int(lo), int(hi))
    print(v)
