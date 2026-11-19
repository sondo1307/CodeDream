import json, random
random.seed(601)
vals = [
    "a", "A", "   B   ", "xin chao", "HELLO WORLD", "  Toi Ten La MINH  ",
    "Python   La   Ngon Ngu   DE HOC", "123 ABC xyz 456", "da chuan hoa roi",
    "     NAM     ", "Hom Nay Troi Dep Qua!", "Ban co khoe KHONG?",
    "X" * 100, " " * 10 + "AbCdE" * 18,
]
words = ["Toi", "THICH", "hoc", "Lap", "TRINH", "python", "Game", "Bot", "Ban", "CHAO", "vui", "Qua"]
while len(vals) < 18:
    s = " " * random.randint(0, 5) + (" " * random.randint(1, 3)).join(random.choice(words) for _ in range(random.randint(3, 12))) + " " * random.randint(0, 5)
    if len(s) <= 100 and s not in vals:
        vals.append(s)
assert all(len(v) <= 100 and v.strip() for v in vals)
print(json.dumps([v + "\n" for v in vals]))
