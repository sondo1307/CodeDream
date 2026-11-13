import json, random, subprocess, os
os.chdir(os.path.dirname(os.path.abspath(__file__)) + "/..")
CODE = "PNSIMPLIFY"
random.seed(1906)
def gen():
    M = 10**6
    t = ["60 40\n", "0 10\n", "0 1\n", "1 1\n", f"{M} {M}\n", f"{M} 1\n", f"1 {M}\n", "999983 1000000\n",
         "720720 1000000\n", "0 1000000\n", "524288 786432\n"]
    while len(t) < 15:
        g = random.randint(1, 1000)
        t.append(f"{g*random.randint(0,M//g)} {g*random.randint(1,M//g)}\n")
    return t
ins = gen()
assert len(ins) == 15
out = []
for i in ins:
    r = subprocess.run(["python3", f"loigiai/{CODE}.py"], input=i, capture_output=True, text=True).stdout
    out.append([i, r])
json.dump(out, open(f"test-sinh/{CODE}.json", "w"), ensure_ascii=False, indent=1)
