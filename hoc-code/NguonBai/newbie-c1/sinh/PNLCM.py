import json, random, subprocess, os
os.chdir(os.path.dirname(os.path.abspath(__file__)) + "/..")
CODE = "PNLCM"
random.seed(1905)
def gen():
    t = ["3 4\n", "1 1\n", "1000 1000\n", "1 1000\n", "997 991\n", "999 1000\n", "1000 500\n", "12 18\n", "7 7\n"]
    while len(t) < 15:
        t.append(f"{random.randint(1,1000)} {random.randint(1,1000)}\n")
    return t
ins = gen()
assert len(ins) == 15
out = []
for i in ins:
    r = subprocess.run(["python3", f"loigiai/{CODE}.py"], input=i, capture_output=True, text=True).stdout
    out.append([i, r])
json.dump(out, open(f"test-sinh/{CODE}.json", "w"), ensure_ascii=False, indent=1)
