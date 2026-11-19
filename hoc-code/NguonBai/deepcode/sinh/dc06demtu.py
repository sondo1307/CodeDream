import json, random
random.seed(602)
vals = [
    "Xin", "  Chao  ", "Toi ten la Nam", "Toi ten la Nam ne", "  mot   hai  ba   bon  ",
    "mot hai ba bon nam", "   mot    hai    ba    bon    nam   sau", "a b c d e f g h i j",
    "Em nam nay 11 tuoi", "Toi thich lap trinh Python va choi da bong",
    " ".join(["a"] * 100), "x" * 200,
    "Minh hoc lop 6A truong THCS Nguyen Du",
]
words = ["toi", "ten", "la", "Minh", "hoc", "lop", "6", "thich", "doc", "sach", "va", "ve", "tranh"]
while len(vals) < 18:
    s = " " * random.randint(0, 3) + (" " * random.randint(1, 4)).join(random.choice(words) for _ in range(random.randint(2, 30))) + " " * random.randint(0, 3)
    if len(s) <= 200 and s not in vals:
        vals.append(s)
assert all(len(v) <= 200 and v.strip() for v in vals)
print(json.dumps([v + "\n" for v in vals]))
