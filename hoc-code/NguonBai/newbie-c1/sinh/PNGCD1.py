import json, random, subprocess, os
os.chdir(os.path.dirname(os.path.abspath(__file__)) + "/..")
CODE = "PNGCD1"
random.seed(1904)
def gen():
    t = ["12 30\n", "1 1\n", "1000 1000\n", "1 1000\n", "997 991\n", "1000 500\n", "17 17\n", "512 768\n", "999 1000\n"]
    while len(t) < 15:
        g = random.randint(1, 50)
        t.append(f"{g*random.randint(1,1000//g)} {g*random.randint(1,1000//g)}\n")
    return t
ins = gen()
assert len(ins) == 15
out = []
for i in ins:
    r = subprocess.run(["python3", f"loigiai/{CODE}.py"], input=i, capture_output=True, text=True).stdout
    out.append([i, r])
json.dump(out, open(f"test-sinh/{CODE}.json", "w"), ensure_ascii=False, indent=1)
