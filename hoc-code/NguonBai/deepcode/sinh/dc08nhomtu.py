import json, random, string

random.seed(8888)
WORDS = ["apple", "ant", "arm", "bee", "bag", "ball", "cat", "cow", "cup", "dog", "duck",
         "egg", "eye", "fish", "fan", "goat", "gift", "hat", "hen", "ice", "ink", "jam",
         "kite", "key", "lion", "leg", "map", "milk", "nose", "net", "owl", "orange", "pen",
         "pig", "queen", "quiz", "rat", "red", "sun", "sea", "tree", "toy", "umbrella", "van",
         "vase", "web", "wolf", "box", "yak", "yes", "zoo", "zebra", "a", "b", "z"]


def mk(ws):
    return str(len(ws)) + "\n" + " ".join(ws) + "\n"


def rword():
    return "".join(random.choice(string.ascii_lowercase) for _ in range(random.randint(1, 6)))


tests = []
tests.append(mk(["hello"]))
tests.append(mk(["a"]))
tests.append(mk(["dog", "dog", "dog"]))
tests.append(mk(["b", "a"]))
tests.append(mk(["car", "ca", "c", "cat", "cab"]))  # thu tu tu dien: c ca cab car cat
tests.append(mk(["zebra", "apple", "mango", "kiwi", "banana"]))  # moi nhom 1 tu
tests.append(mk(["sun", "sea", "sky", "star", "sea", "sun", "sand"]))
tests.append(mk(["aa", "a", "aaa", "ab", "a", "b"]))
tests.append(mk(["apple"] * 200))
tests.append(mk([random.choice(WORDS) for _ in range(200)]))
tests.append(mk([rword() for _ in range(200)]))
tests.append(mk([chr(97 + i % 26) * (1 + i // 26) for i in range(200)]))
for n in [10, 25, 60, 120, 199]:
    tests.append(mk([random.choice(WORDS) if random.random() < 0.6 else rword() for _ in range(n)]))
print(json.dumps(tests))
