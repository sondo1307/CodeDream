import json, random
random.seed(1102)
from fractions import Fraction

def tie(a, b):
    # thương*100 có phần lẻ đúng 0.5 -> làm tròn mơ hồ, bỏ
    return b != 0 and (200 * a) % (2 * b) == b

cases = [(0, 0), (0, 1), (1, 0), (10**9, 0), (0, 10**9), (10**9, 10**9), (10**9, 1),
         (1, 10**9), (1, 3), (2, 3), (10, 5), (22, 7), (10**9, 7), (999999999, 1000000000),
         (100, 6)]
cases = [c for c in cases if not tie(*c)]
seen = set(cases) | {(7, 2), (15, 0)}
while len(cases) < 20:
    if len(cases) % 2:
        a, b = random.randint(0, 10**9), random.randint(1, 10**9)
    else:
        a, b = random.randint(0, 1000), random.randint(1, 50)
    if (a, b) in seen or tie(a, b):
        continue
    seen.add((a, b)); cases.append((a, b))
print(json.dumps([f"{a}\n{b}\n" for a, b in cases]))
