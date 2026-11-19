import json, random

random.seed(888)
WORDS = ["toi", "ban", "hoc", "python", "vui", "lam", "code", "di", "choi", "an", "com",
         "nha", "truong", "lop", "sach", "but", "meo", "cho", "ga", "ca", "xanh", "do",
         "dep", "hay", "rat", "moi", "ngay", "thu", "hai", "ba"]


def rcase(w):
    r = random.random()
    if r < 0.6:
        return w
    if r < 0.8:
        return w.capitalize()
    return w.upper()


tests = []
tests.append("Python\n")
tests.append("a b c d e\n")  # tat ca 1 lan, chon a
tests.append("e d c b a\n")  # chon e (xuat hien som nhat)
tests.append("Meo MEO meo mEo\n")
tests.append("cho meo cho meo\n")  # hoa, chon cho
tests.append("ga ca ca ga GA CA\n")  # hoa 3-3 chon ga
tests.append("Toi di hoc TOI di choi toi di an\n")  # toi 3 di 3 -> toi
tests.append("hay rat hay RAT rat\n")  # rat 3
tests.append(" ".join(["ab"] * 1000) + "\n")
tests.append("z y x z y x Y X\n")  # y 3, x 3, z 2 -> y
for n, k in [(10, 4), (30, 8), (100, 15), (300, 30), (1000, 30), (1000, 5), (999, 20), (500, 2)]:
    pool = random.sample(WORDS, k)
    tests.append(" ".join(rcase(random.choice(pool)) for _ in range(n)) + "\n")
# 1000 tu, hai tu hoa nhau, tu dung truoc xuat hien lan dau sau 1 chut
v = ["hai"] * 500 + ["ba"] * 500
random.shuffle(v)
tests.append(" ".join(rcase(x) for x in v) + "\n")
print(json.dumps(tests))
