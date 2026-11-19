import json, random
random.seed(1604)
cases = ["0", "1", "10", "01", "11", "00", "101010", "0" * 1000, "1" * 1000,
         "10" * 500, "01" * 500, "1" * 500 + "0" * 500, "0" * 999 + "1", "110011100001"]
while len(cases) < 19:
    n = random.choice([20, 100, 1000])
    p = random.choice([0.3, 0.5, 0.8])
    s = "".join("1" if random.random() < p else "0" for _ in range(n))
    if s not in cases and s != "0111001101":
        cases.append(s)
print(json.dumps([s + "\n" for s in cases]))
