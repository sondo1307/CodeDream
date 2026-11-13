import json, random, subprocess, os
os.chdir(os.path.dirname(os.path.abspath(__file__)) + "/..")
CODE = "PNGETNUM2"
random.seed(1908)
def gen():
    t = ["2107593\n", "1000000\n", "9999999\n", "1000001\n", "1200345\n", "5000099\n", "3010203\n",
         "1100000\n", "7654321\n", "4000999\n"]
    while len(t) < 15:
        t.append(f"{random.randint(10**6, 10**7-1)}\n")
    return t
ins = gen()
assert len(ins) == 15
out = []
for i in ins:
    r = subprocess.run(["python3", f"loigiai/{CODE}.py"], input=i, capture_output=True, text=True).stdout
    out.append([i, r])
json.dump(out, open(f"test-sinh/{CODE}.json", "w"), ensure_ascii=False, indent=1)
