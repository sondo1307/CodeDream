import random, sys
i = int(sys.argv[1]); random.seed(i)
# ngay 1: a >= 0, ngay 2: b = a + x + y + z, b - y >= 0 tu nhien; n = a + b <= 10000
fixed = [(0,1,1,1),(1,1,1,1),(0,3333,3333,3334),(5000-3,1,1,1),(100,1000,2000,3000),(0,9998,1,1),(0,1,9998,1),(0,1,1,9998)]
while True:
    if i < len(fixed): a, x, y, z = fixed[i]
    else:
        x = random.randint(1, 3000); y = random.randint(1, 3000); z = random.randint(1, 3000)
        a = random.randint(0, 3000)
    b = a + x + y + z; n = a + b
    if 1 <= n <= 10000: break
    i = 99; random.seed(random.random())
print(n); print(x); print(y); print(z)
