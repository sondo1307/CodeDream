import json, random
random.seed(506)
ns = [1, 7, 10, 100, 1000000000, 999999999, 123456789, 1001, 12321, 120, 905000, 4000300, 987654321, 102030405, 11, 1000000]
while len(ns) < 19:
    x = random.randint(10**7, 10**9 - 1)
    if x not in ns:
        ns.append(x)
print(json.dumps([f"{n}\n" for n in ns]))
