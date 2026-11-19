import json, random
random.seed(704)
TEN = ["An", "Binh", "Chi", "Dung", "Giang", "Hoa", "Huy", "Khoa", "Lan", "Linh", "Mai",
       "Minh", "Nam", "Ngoc", "Phuc", "Quan", "Son", "Tam", "Thao", "Trang", "Tuan", "Vy"]
def bo(hang, k, ten):
    return " ".join(hang) + "\n" + str(k) + "\n" + ten + "\n"
cap = [bo(["An"], 1, "Ti"), bo(["An"], 2, "Ti"), bo(["An", "Binh", "Chi"], 1, "Ti"),
       bo(["An", "Binh", "Chi"], 4, "Ti"), bo(["An", "Binh", "Chi"], 3, "Ti"),
       bo(["Nam", "Nam"], 2, "Nam"), bo(["Lan", "Mai"], 2, "Tun")]
big = [random.choice(TEN) for _ in range(50)]
cap += [bo(big, 1, "Ti"), bo(big, 51, "Ti"), bo(big, 26, "Ti")]
while len(cap) < 18:
    n = random.choice([random.randint(2, 10), random.randint(30, 50)])
    h = [random.choice(TEN) for _ in range(n)]
    cap.append(bo(h, random.randint(1, n + 1), random.choice(["Ti", "Teo", "Bin", "Na"])))
out, seen = [], {"An Binh Chi\n2\nTi\n"}
for s in cap:
    if s not in seen:
        seen.add(s); out.append(s)
print(json.dumps(out))
