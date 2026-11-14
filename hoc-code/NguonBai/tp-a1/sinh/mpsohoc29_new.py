import random, sys
i = int(sys.argv[1]); random.seed(i)
# b >= 2, a chia het cho b-1
fixed = [(1,2),(1000,2),(999,1000),(1000,3),(10,11),(500,501),(12,5),(1000,1001-500)]
if i < len(fixed): a, b = fixed[i]
else:
    b = random.randint(2, 100); a = (b-1) * random.randint(1, 1000 // (b-1))
assert a % (b-1) == 0 and 1 <= a <= 1000 and 2 <= b <= 1000
print(a); print(b)
