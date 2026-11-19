import json, random
random.seed(505)
ns = [0, 1, 9, 10, 100, 1000000000000000000, 999999999999999999, 123456789,
      2026, 1000000007, 909090909090909090, 111111111111111111, 5, 800000000000000008]
while len(ns) < 18:
    x = random.randint(10**12, 10**18 - 1)
    if x not in ns:
        ns.append(x)
print(json.dumps([f"{n}\n" for n in ns]))
