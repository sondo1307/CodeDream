import json, random, subprocess, os
os.chdir(os.path.dirname(os.path.abspath(__file__)) + "/..")
CODE = "PNCNUM2"
random.seed(167)
R = random.randint
def seq(n, lo=-10**9, hi=10**9, sep=" "):
    return sep.join(str(R(lo, hi)) for _ in range(n))
def gen():
    t=[25,1,2,3,44,45,22,23,10,30,40,R(4,43),15,5,20]
    return [f"{x}\n" for x in t]
ins = gen()
assert len(ins) == 15
out = []
for i in ins:
    r = subprocess.run(["python3", f"loigiai/{CODE}.py"], input=i, capture_output=True, text=True, timeout=10).stdout
    out.append([i, r])
json.dump(out, open(f"test-sinh/{CODE}.json", "w"), ensure_ascii=False, indent=1)
