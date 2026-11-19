import json, random
random.seed(1103)

# Chuỗi "sai" không mơ hồ: không có khoảng trắng đầu/cuối, không +, không số 0 ở đầu.
khong_so = ["mot", "hai", "3.5", "abc", "1.0", "x", "5a", "muoi", "?", "ba muoi", "2,5", "level"]
ngoai = ["0", "11", "15", "-1", "-10", "100", "999999", "-3", "20"]

cases = [
    ["1"], ["10"], ["0", "1"], ["11", "10"], ["-5", "abc", "5"],
    ["abc", "3.5", "0", "11", "2"],
    ["8", "abc", "100"],             # dòng đầu đã hợp lệ, phần sau không đọc
    ["x", "9", "3", "hai"],
    ["-1", "-2", "-3", "4"],
]
while len(cases) < 18:
    k = random.randint(3, 25)
    ds = [random.choice(khong_so) if random.random() < 0.5 else random.choice(ngoai) for _ in range(k)]
    ds.append(str(random.randint(1, 10)))
    for _ in range(random.randint(0, 3)):
        ds.append(random.choice(khong_so + ngoai + [str(random.randint(1, 10))]))
    if ds not in cases:
        cases.append(ds)
print(json.dumps(["\n".join(c) + "\n" for c in cases]))
