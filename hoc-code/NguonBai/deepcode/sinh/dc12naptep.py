import json, random
random.seed(1206)
ND = ["Thu quy lop", "Mua but", "Mua nuoc", "In anh", "Thue xe", "Mua hoa", "Ban giay vun", "Mua vo"]
HONG = ["abc", "1|THU|Thu quy lop", "2|CHI|Mua but|20000|them", "x|CHI|Mua nuoc|5000",
        "3|THUE|Thue xe|300000", "4|thu|Thu quy lop|100000", "5|CHI|Mua hoa|0",
        "6|CHI|In anh|-60000", "7|THU|Ban giay vun|tam muoi", "8|CHI|Mua vo|12.5",
        "9.5|THU|Thu quy lop|1000", "10|CHI|Mua but", "11 THU Thu quy lop 50000",
        "12|Chi|Mua nuoc|3000", "13|CHI|Mua but|20k", "THU|14|Thu quy lop|50000", "||||"]
def ok():
    return f"{random.randint(1, 999)}|{random.choice(['THU', 'CHI'])}|{random.choice(ND)}|{random.randint(1, 1000) * 1000}"
def mk(lines):
    return f"{len(lines)}\n" + "".join(l + "\n" for l in lines)
tests = []
tests.append(mk(["1|THU|Thu quy lop|1"]))
tests.append(mk(["1|CHI|Mua but|1"]))
tests.append(mk(["abc"]))
tests.append(mk(["5|CHI|Mua hoa|0"]))
tests.append(mk(HONG))                         # tat ca hong
tests.append(mk(["1|THU|Thu quy lop|300000", "2|THU|Ban giay vun|50000"]))
tests.append(mk(["1|CHI|Mua but|20000", "2|CHI|Mua nuoc|15000", "ma|CHI|In anh|10000"]))
tests.append(mk(["1|THU|Thu quy lop|1000000000"] * 100))
tests.append(mk([f"{i}|CHI|Mua vo|{i * 1000}" for i in range(1, 101)]))
tests.append(mk(["1|THU|Thu quy lop|500000"] + HONG[1:10]))
for k in range(8):
    n = random.choice([random.randint(3, 15), random.randint(40, 100)])
    lines = [random.choice(HONG) if random.random() < 0.4 else ok() for _ in range(n)]
    tests.append(mk(lines))
assert len(set(tests)) == len(tests)
print(json.dumps(tests))
