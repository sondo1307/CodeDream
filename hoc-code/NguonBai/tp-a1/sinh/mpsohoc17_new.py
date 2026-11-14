import random, sys
i = int(sys.argv[1]); random.seed(i)
def f(v):
    return str(int(v)) if v == int(v) else str(v)
if i == 0: n,a,b,x,y = 0,0,0,0,0
elif i == 1: n,a,b,x,y = 10000,10000,10000,10000,0
elif i == 2: n,a,b,x,y = 10000,10000,10000,0,10000
elif i == 3: n,a,b,x,y = 10000,10000,10000,0,0
elif i == 4: n,a,b,x,y = 20,4,4,10,10
elif i == 5: n,a,b,x,y = 10,1,0,3,7
elif i == 6: n,a,b,x,y = 40,2.5,0.5,20,15
elif i == 7: n,a,b,x,y = 25,0.25,1.5,9,13
elif i < 11:
    n = random.randint(1, 100); x = random.randint(0, n); y = random.randint(0, n-x)
    a = random.randint(0, 10); b = random.randint(0, 10)
else:
    n = random.randint(1, 10000); x = random.randint(0, n); y = random.randint(0, n-x)
    a = random.randint(0, 10000); b = random.randint(0, 10000)
    if i >= 13: a = random.randint(0, 200)/4; b = random.randint(0, 200)/4
z = n - x - y
for v in (n,a,b,x,y,z): print(f(v))
