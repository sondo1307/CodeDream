import json, random
random.seed(604)
tests = [
    ["Bye"], ["Xin chao", "bYe"], ["Ban la ai?", "BYE"], ["?", "bye"],
    ["Ban ten gi?", "Ban may tuoi?", "Ban o dau?", "bye"],
    ["Toi la Nam", "Toi hoc lop 6", "bye"],
    ["Ban co khoe khong ?", "Co ? nhe", "?? ", "bye"],
    ["Tam biet", "goodbye", "bye bye", "Bye"],
    ["Cau hoi?", "Cau thuong.", "Cau than!", "bye"],
]
tests[6] = ["Ban co khoe khong ?", "Co ? nhe", "??", "bye"]
cau = ["Xin chao", "Ban ten gi?", "Ban thich gi?", "Toi thich doc sach", "Hom nay vui qua!", "Ban hoc lop may?", "Toi 12 tuoi", "Ok", "Python la gi?", "Cam on ban"]
for n in [99, 99, 50, 20, 10, 7]:
    t = [random.choice(cau) for _ in range(n)] + [random.choice(["bye", "BYE", "Bye"])]
    tests.append(t)
tests.append(["Ban co hoi gi?"] * 99 + ["bye"])
tests.append(["Khong hoi gi"] * 99 + ["bYE"])
out = []
for t in tests:
    assert len(t) <= 100 and all(x and x == x.strip() for x in t) and t[-1].lower() == "bye"
    assert all(x.lower() != "bye" for x in t[:-1])
    s = "\n".join(t) + "\n"
    assert s not in out
    out.append(s)
print(json.dumps(out))
