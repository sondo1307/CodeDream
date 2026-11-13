import json, random, subprocess, os
os.chdir(os.path.dirname(os.path.abspath(__file__)) + "/..")
CODE = "PNLIST2"
random.seed(172)
R = random.randint
def seq(n, lo=-10**9, hi=10**9, sep=" "):
    return sep.join(str(R(lo, hi)) for _ in range(n))
def gen():
    t=["4\n1\n4\n6\n9","1\n5","1\n-1000000000","2\n1000000000\n-1000000000","3\n0\n0\n0","5\n-7\n3\n2\n1\n8","2\n-5\n-5"]
    for n in [10,50,100,1000,5000,20000,25000,25000]:
        t.append(f"{n}\n"+seq(n,sep="\n"))
    return [x+"\n" for x in t]
ins = gen()
assert len(ins) == 15
out = []
for i in ins:
    r = subprocess.run(["python3", f"loigiai/{CODE}.py"], input=i, capture_output=True, text=True, timeout=10).stdout
    out.append([i, r])
json.dump(out, open(f"test-sinh/{CODE}.json", "w"), ensure_ascii=False, indent=1)
