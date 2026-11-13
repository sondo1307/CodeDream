import json, random, subprocess, os
os.chdir(os.path.dirname(os.path.abspath(__file__)) + "/..")
CODE = "PNMULMOD"
random.seed(158)
R = random.randint
def seq(n, lo=-10**9, hi=10**9, sep=" "):
    return sep.join(str(R(lo, hi)) for _ in range(n))
def gen():
    t=["1 4 100","2 5 11","1 1 1","5 5 7","1 100000 1000000000","1 100000 1000000007"[:0]+"1 100000 999999937","3 7 1","99999 100000 1000000000","1 20 1000000000","1 12 479001601","50000 100000 998244353",f"{R(1,1000)} {R(50000,100000)} {R(1,10**9)}","10 20 2","1 1 1000000000","17 17 5"]
    return [x+"\n" for x in t[:15]]
ins = gen()
assert len(ins) == 15
out = []
for i in ins:
    r = subprocess.run(["python3", f"loigiai/{CODE}.py"], input=i, capture_output=True, text=True, timeout=10).stdout
    out.append([i, r])
json.dump(out, open(f"test-sinh/{CODE}.json", "w"), ensure_ascii=False, indent=1)
