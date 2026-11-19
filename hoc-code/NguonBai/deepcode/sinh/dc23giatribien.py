import json, random
random.seed(2302)
cap = [(-1000, 1000), (-1000, -998), (998, 1000), (0, 2), (-2, 0), (-1, 1),
       (1, 100), (-500, 500), (-1000, 0), (0, 1000), (5, 7), (-10, -5)]
while len(cap) < 18:
    a = random.randint(-1000, 998)
    b = random.randint(a + 2, 1000)
    if (a, b) not in cap and (a, b) != (0, 10):
        cap.append((a, b))
print(json.dumps([f"{a} {b}\n" for a, b in cap]))
