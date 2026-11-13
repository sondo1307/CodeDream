import json, random, subprocess, os
os.chdir(os.path.dirname(os.path.abspath(__file__)) + "/..")
CODE = "PNPERFECT"
random.seed(155)
R = random.randint
def seq(n, lo=-10**9, hi=10**9, sep=" "):
    return sep.join(str(R(lo, hi)) for _ in range(n))
def gen():
    t=[1,6,10,28,496,8128,2,12,27,945,999999,1000000,8127,8129,720720]
    return [f"{x}\n" for x in t]
ins = gen()
assert len(ins) == 15
out = []
for i in ins:
    r = subprocess.run(["python3", f"loigiai/{CODE}.py"], input=i, capture_output=True, text=True, timeout=10).stdout
    out.append([i, r])
json.dump(out, open(f"test-sinh/{CODE}.json", "w"), ensure_ascii=False, indent=1)
