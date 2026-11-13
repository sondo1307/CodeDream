import json, random, subprocess, os
os.chdir(os.path.dirname(os.path.abspath(__file__)) + "/..")
CODE = "PNMOD4"
random.seed(1901)
def gen():
    R = lambda: random.randint(-99, 99)
    t = ["2 8 6 1 11\n", "0 0 0 0 1\n", "99 99 99 99 100\n", "-99 -99 -99 -99 100\n", "-99 -99 99 99 100\n",
         "-5 3 2 7 13\n", "1 1 1 1 1\n", "-3 1 1 1 7\n", "50 -50 4 7 9\n"]
    while len(t) < 15:
        t.append(f"{R()} {R()} {R()} {R()} {random.randint(1,100)}\n")
    return t
ins = gen()
assert len(ins) == 15
out = []
for i in ins:
    r = subprocess.run(["python3", f"loigiai/{CODE}.py"], input=i, capture_output=True, text=True).stdout
    out.append([i, r])
json.dump(out, open(f"test-sinh/{CODE}.json", "w"), ensure_ascii=False, indent=1)
