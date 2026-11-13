import json, random, subprocess, os
os.chdir(os.path.dirname(os.path.abspath(__file__)) + "/..")
CODE = "PNMOD5"
random.seed(1902)
def gen():
    M = 10**9
    R = lambda: random.randint(-M, M)
    t = ["10 1 5 7\n", f"{M} {M} {M} {M}\n", f"{-M} {-M} {-M} {M}\n", f"{M} {M} {M} 999999937\n",
         f"{-M} {M} {M} 999999937\n", "0 0 0 1\n", f"{M} {M} {M} 1\n", "-1 1 1 1000000000\n", "-7 3 2 5\n"]
    while len(t) < 15:
        t.append(f"{R()} {R()} {R()} {random.randint(1,M)}\n")
    return t
ins = gen()
assert len(ins) == 15
out = []
for i in ins:
    r = subprocess.run(["python3", f"loigiai/{CODE}.py"], input=i, capture_output=True, text=True).stdout
    out.append([i, r])
json.dump(out, open(f"test-sinh/{CODE}.json", "w"), ensure_ascii=False, indent=1)
