import json, random
random.seed(2403)
tu = ["python", "game", "data", "code", "loop", "list", "pygame", "github", "test", "bug",
      "ham", "bien", "dict", "string", "if", "for", "while", "AI", "web", "demo"]
def bien(w):
    return "".join(c.upper() if random.random() < 0.3 else c for c in w)
cap = [
    "Python\n",
    "a\n",
    "game game game\n",
    "GAME Game game gAmE\n",
    "code bug test demo\n",
    "Data data DATA dataset\n",
    "x y x z y x\n",
    "for if while for If WHILE for\n",
    " ".join(["python"] * 200) + "\n",
    " ".join(f"tu{i}" for i in range(200)) + "\n",
    "Loop3 loop3 LOOP3 list2\n",
]
while len(cap) < 18:
    k = random.choice([5, 20, 50, 120, 200])
    pool = random.sample(tu, random.randint(3, len(tu)))
    s = " ".join(bien(random.choice(pool)) for _ in range(k)) + "\n"
    if s not in cap:
        cap.append(s)
print(json.dumps(cap))
