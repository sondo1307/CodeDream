import json, random
random.seed(2304)
TU = ["Them", "Sua", "loi", "chuc", "nang", "tim", "kiem", "diem", "danh", "sach", "hoc", "sinh",
      "trung", "binh", "xep", "loai", "giao", "dien", "README", "kiem", "thu", "toi", "uu", "code"]
def h():
    return "".join(random.choice("0123456789abcdef") for _ in range(40))
def msg():
    return " ".join(random.choice(TU) for _ in range(random.randint(1, 7)))
def test(n):
    return f"{n}\n" + "".join(f"{h()} {msg()}\n" for _ in range(n))
ds = [
    "1\n0000000000000000000000000000000000000000 Initial commit\n",
    "1\nffffffffffffffffffffffffffffffffffffffff X\n",
    "2\naaaaaaa111111111111111111111111111111111 Initial commit\naaaaaaa222222222222222222222222222222222 Initial commit\n",
]
for n in [2, 3, 4, 5, 6, 8, 10, 15, 20, 30, 50, 99, 100, 100]:
    ds.append(test(n))
print(json.dumps(ds))
