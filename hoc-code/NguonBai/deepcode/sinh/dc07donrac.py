import json, random
random.seed(705)
DO = ["but", "giay", "rac", "thuoc", "vo", "tay", "keo", "hop", "coc", "sach", "binh", "la"]
def bo(a, x):
    return " ".join(a) + "\n" + x + "\n"
cap = [bo(["rac"], "rac"), bo(["but"], "rac"), bo(["rac"] * 100, "rac"),
       bo(["rac", "rac", "rac"], "rac"), bo(["but", "giay"], "rac"),
       bo(["rac", "but", "rac"], "rac"), bo(["but", "rac", "giay"], "but"),
       bo(["vo", "vo", "keo"], "keo"), bo(["rac", "racrac", "rac"], "rac"),
       bo(["coc", "hop", "coc", "hop"], "hop")]
big = [random.choice(DO) for _ in range(100)]
cap += [bo(big, "rac"), bo(big, "dao")]
while len(cap) < 19:
    n = random.choice([random.randint(2, 12), random.randint(50, 100)])
    pool = random.sample(DO, random.randint(2, 5))
    a = [random.choice(pool) for _ in range(n)]
    cap.append(bo(a, random.choice(pool)))
out, seen = [], {"but giay rac thuoc rac rac\nrac\n"}
for s in cap:
    if s not in seen:
        seen.add(s); out.append(s)
print(json.dumps(out))
