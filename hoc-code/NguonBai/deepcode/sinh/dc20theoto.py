import json, random
random.seed(2004)
# Tên tổ dạng To1..To9 để thứ tự bảng chữ cái trùng thứ tự tự nhiên.
def bo(ds):
    return f"{len(ds)}\n" + "".join(f"{t} {d}\n" for t, d in ds)
tests = [bo([("To1", 1)]), bo([("To3", 100)]),
         bo([("To2", 10), ("To1", 10)]),                       # hòa -> tên nhỏ nhất
         bo([("To3", 5), ("To2", 7), ("To1", 4), ("To1", 3), ("To2", 5)]),  # To2 dẫn
         bo([("To4", 50), ("To4", 50), ("To4", 1)]),
         bo([("To5", 30), ("To2", 20), ("To2", 10), ("To9", 30), ("To1", 29)]),  # hòa To2 To5 To9
         bo([("To1", 1), ("To2", 2), ("To3", 3), ("To4", 4)])]
specs = [(10, 3), (30, 4), (100, 5), (200, 9), (500, 6), (1000, 9), (1000, 2), (1000, 9),
         (1000, 1), (50, 9)]
for n, m in specs:
    names = random.sample([f"To{i}" for i in range(1, 10)], m)
    tests.append(bo([(random.choice(names), random.randint(1, 100)) for _ in range(n)]))
# Tổng bằng nhau giữa nhiều tổ, n lớn
ds = []
for t in ["To7", "To3", "To5"]:
    ds += [(t, 100)] * 300
random.shuffle(ds)
tests.append(bo(ds))
assert len(set(tests)) == len(tests)
print(json.dumps(tests))
