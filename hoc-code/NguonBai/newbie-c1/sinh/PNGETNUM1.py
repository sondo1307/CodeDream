import json, random, subprocess, os
os.chdir(os.path.dirname(os.path.abspath(__file__)) + "/..")
CODE = "PNGETNUM1"
random.seed(1907)
def gen():
    t = ["94\n", "10\n", "99\n", "20\n", "11\n", "50\n", "19\n", "90\n"]
    while len(t) < 15:
        x = f"{random.randint(10,99)}\n"
        if x not in t: t.append(x)
    return t
ins = gen()
assert len(ins) == 15
out = []
for i in ins:
    r = subprocess.run(["python3", f"loigiai/{CODE}.py"], input=i, capture_output=True, text=True).stdout
    out.append([i, r])
json.dump(out, open(f"test-sinh/{CODE}.json", "w"), ensure_ascii=False, indent=1)
