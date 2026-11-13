import sys, random
i = int(sys.argv[1]); random.seed(19100 + i)
lines = []
if i == 0: lines = [(1,1)]
elif i == 1: lines = [(3,p) for p in range(1,8)]
elif i == 2: lines = [(4,p) for p in range(1,16)]
elif i == 3: lines = [(31,1),(31,2**31-1),(31,2**30),(31,2**30+1),(31,2**30-1)]
elif i == 4: lines = [(f,1) for f in range(1,32)] + [(f,(1<<f)-1) for f in range(1,32)]
else:
    cnt = 5000 if i >= 13 else random.randint(1, 50)
    for _ in range(cnt):
        f = random.randint(1, 31)
        lines.append((f, random.randint(1, (1 << f) - 1)))
print("\n".join(f"{a} {b}" for a, b in lines) + "\n0 0")
