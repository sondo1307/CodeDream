import json, random, subprocess, os
os.chdir(os.path.dirname(os.path.abspath(__file__)) + "/..")
CODE = "PNCALG"
random.seed(165)
R = random.randint
def seq(n, lo=-10**9, hi=10**9, sep=" "):
    return sep.join(str(R(lo, hi)) for _ in range(n))
def gen():
    t=["4 3","1 1","1 2","2 1","1 1000","1000 1","1000 1000","999 1000","999 999","2 2","3 3",f"{R(1,1000)} {R(1,1000)}",f"{R(1,1000)} {R(1,1000)}","500 777","10 10"]
    return [x+"\n" for x in t]
ins = gen()
assert len(ins) == 15
out = []
for i in ins:
    r = subprocess.run(["python3", f"loigiai/{CODE}.py"], input=i, capture_output=True, text=True, timeout=10).stdout
    out.append([i, r])
json.dump(out, open(f"test-sinh/{CODE}.json", "w"), ensure_ascii=False, indent=1)
