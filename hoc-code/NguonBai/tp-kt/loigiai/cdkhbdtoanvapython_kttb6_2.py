import sys
a, b = map(int, sys.stdin.read().split()[:2])
dai = a * 100  # doi ra cm
# hang 1: cay o vi tri 0, b, 2b, ...
hang1 = dai // b + 1
# hang 2: cay o vi tri b/2, 3b/2, ... (so le)
if 2 * dai >= b:
    hang2 = (2 * dai - b) // (2 * b) + 1
else:
    hang2 = 0
print(2 * (hang1 + hang2))
