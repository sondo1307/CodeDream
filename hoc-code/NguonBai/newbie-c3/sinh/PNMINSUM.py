import json, random, subprocess, os
os.chdir(os.path.dirname(os.path.abspath(__file__)) + "/..")
CODE = "PNMINSUM"
random.seed(157)
R = random.randint
def seq(n, lo=-10**9, hi=10**9, sep=" "):
    return sep.join(str(R(lo, hi)) for _ in range(n))
def gen():
    t=[1,6,8,2,999999937,10**9,999950884,36,735134400,998001,R(1,10**9),R(1,10**9),97*1000003,12,4]
    return [f"{x}\n" for x in t]
ins = gen()
assert len(ins) == 15
out = []
for i in ins:
    r = subprocess.run(["python3", f"loigiai/{CODE}.py"], input=i, capture_output=True, text=True, timeout=10).stdout
    out.append([i, r])
json.dump(out, open(f"test-sinh/{CODE}.json", "w"), ensure_ascii=False, indent=1)
