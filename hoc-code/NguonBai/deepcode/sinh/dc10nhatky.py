import json, random
random.seed(1001)
TU = ("hoc lam bai tap doc sach choi da bong ve tranh an com ngu som di boi "
      "toan van tieng anh python giai don dep phong giup me tuoi cay chay bo "
      "xem phim nghe nhac viet code hom nay rat vui met nhung co gang").split()


def cau(rng):
    w = [rng.choice(TU) for _ in range(rng.randint(1, 8))]
    w[0] = w[0].capitalize()
    return " ".join(w)


tests = [
    "1\nHom nay hoc Python\n",
    "1\nA\n",
    "2\nSang: hoc bai\nChieu: choi bong da\n",
    "3\nNgay 1 - hoc 2 gio\nNgay 2 - hoc 3 gio!\nNgay 3 - nghi ngoi.\n",
    "3\nhoc\nhoc\nhoc\n",
    "4\n1. Dong da co so\n2. Dong nay cung co so\n10\n99 bai tap\n",
    "2\nToi thich mon Toan va mon Tin hoc, con ban thich mon gi?\nOk\n",
    "5\nhoc python\nHOC PYTHON\nHoc Python\nhOC pYTHON\nHoc  Python\n",
]
r = random.Random(7)
for n in (6, 9, 15, 30, 50, 77, 100, 100, 100):
    tests.append(f"{n}\n" + "".join(cau(r) + "\n" for _ in range(n)))
assert len(set(tests)) == len(tests)
print(json.dumps(tests))
