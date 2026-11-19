import json, random
random.seed(507)
ps = [(1, 1), (1, 1000000000), (1000000000, 1), (1000000000, 1000000000), (6, 6),
      (18, 12), (5, 25), (100, 75), (17, 13), (999999937, 999999929),
      (999999937, 2), (1000000000, 999999999), (536870912, 1000000000), (36, 48),
      (123456789, 987654321), (840, 3150)]
while len(ps) < 19:
    g = random.randint(1, 1000)
    a = g * random.randint(1, 10**6)
    b = g * random.randint(1, 10**6)
    if (a, b) not in ps:
        ps.append((a, b))
print(json.dumps([f"{a}\n{b}\n" for a, b in ps]))
