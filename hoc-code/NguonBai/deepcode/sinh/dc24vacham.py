import json, random
random.seed(2404)
cap = [
    ((0, 0, 1, 1), (0, 0, 1, 1)),          # trung nhau
    ((0, 0, 1, 1), (1, 0, 1, 1)),          # cham canh phai
    ((0, 0, 1, 1), (1, 1, 1, 1)),          # cham goc
    ((10, 10, 20, 20), (10, 30, 20, 5)),   # cham canh duoi
    ((10, 10, 20, 20), (29, 29, 5, 5)),    # chung 1x1
    ((100, 100, 300, 300), (150, 150, 10, 10)),  # nam trong
    ((150, 150, 10, 10), (100, 100, 300, 300)),  # nam trong (dao)
    ((0, 0, 500, 1), (250, 0, 1, 500)),    # chu thap
    ((0, 0, 500, 500), (1000, 1000, 500, 500)),
    ((500, 500, 500, 500), (999, 999, 1, 1)),
    ((1000, 1000, 500, 500), (1000, 0, 500, 500)),  # cham canh tren
    ((1000, 1000, 500, 500), (500, 1000, 500, 500)), # cham canh trai
    ((0, 0, 100, 100), (200, 50, 10, 10)),  # cach xa ngang
    ((40, 40, 30, 30), (0, 0, 41, 41)),
    ((40, 40, 30, 30), (0, 0, 40, 41)),
]
while len(cap) < 19:
    a = (random.randint(0, 300), random.randint(0, 300), random.randint(1, 200), random.randint(1, 200))
    b = (random.randint(0, 300), random.randint(0, 300), random.randint(1, 200), random.randint(1, 200))
    if (a, b) not in cap:
        cap.append((a, b))
print(json.dumps([" ".join(map(str, a)) + "\n" + " ".join(map(str, b)) + "\n" for a, b in cap]))
