import json, random
random.seed(605)
vals = [
    "ko", "J", "  BN  ", "dc", "kokoro", "ko dc j bn", "KO   DC   J   BN",
    "bn oi bn lam j vay", "toi ko biet", "dcj kob bnn jj", "Toi Di Hoc",
    "   lam   sao   de   hoc   dc   ", "ko ko ko ko ko", "ban khong duoc gi",
]
words = ["ko", "dc", "j", "bn", "toi", "di", "hoc", "Ko", "DC", "lam", "choi", "kokoro", "bnn", "jj", "game", "Ban"]
while len(vals) < 18:
    s = " " * random.randint(0, 2) + (" " * random.randint(1, 3)).join(random.choice(words) for _ in range(random.randint(5, 30))) + " " * random.randint(0, 2)
    if s not in vals:
        vals.append(s)
assert all(v.strip() for v in vals)
print(json.dumps([v + "\n" for v in vals]))
