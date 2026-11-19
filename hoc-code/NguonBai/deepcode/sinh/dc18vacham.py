import json, random
random.seed(1801)
PUB = {"0 0 50 50\n40 40 20 20\n"}
def s(a, b):
    return " ".join(map(str, a)) + "\n" + " ".join(map(str, b)) + "\n"
cases = [
    ((0, 0, 50, 50), (50, 0, 20, 20)),        # cham mep phai -> khong
    ((0, 0, 50, 50), (0, 50, 50, 50)),        # cham mep duoi -> khong
    ((0, 0, 50, 50), (49, 49, 10, 10)),       # chong 1x1
    ((0, 0, 50, 50), (50, 50, 10, 10)),       # cham goc
    ((10, 10, 5, 5), (10, 10, 5, 5)),         # trung nhau
    ((0, 0, 100, 100), (20, 20, 10, 10)),     # nam trong
    ((-1000, -1000, 1, 1), (1000, 1000, 1000, 1000)),
    ((-1000, -1000, 1000, 1000), (1000, 1000, 1000, 1000)),
    ((-1000, -1000, 1000, 1000), (-1, -1, 1000, 1000)),
    ((0, 0, 1000, 10), (500, -100, 10, 1000)),  # hinh chu thap
    ((0, 0, 30, 30), (100, 0, 30, 30)),       # xa theo x
    ((0, 0, 30, 30), (10, 200, 5, 5)),        # x chong, y xa
    ((-5, -5, 1, 1), (-5, -5, 1, 1)),
    ((5, 5, 1, 1), (4, 4, 1, 1)),             # cham goc nho
]
out = [s(a, b) for a, b in cases]
while len(out) < 18:
    a = (random.randint(-60, 60), random.randint(-60, 60), random.randint(1, 60), random.randint(1, 60))
    b = (random.randint(-60, 60), random.randint(-60, 60), random.randint(1, 60), random.randint(1, 60))
    t = s(a, b)
    if t not in out and t not in PUB:
        out.append(t)
print(json.dumps(out))
