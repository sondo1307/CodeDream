import json, random, subprocess, os
os.chdir(os.path.dirname(os.path.abspath(__file__)) + "/..")
CODE = "PNLIST3"
random.seed(173)
R = random.randint
def seq(n, lo=-10**9, hi=10**9, sep=" "):
    return sep.join(str(R(lo, hi)) for _ in range(n))
def gen():
    t=["4\n1 4 5 9","5\n1 4 5 6 9","1\n0","1\n-1000000000","1\n1000000000","1\n7","5\n2 4 6 8 10","5\n1 3 5 7 9","6\n-3 -2 -1 0 1 2",
       "3\n1000000000 1000000000 1000000000","3\n-1000000000 -999999999 -999999997"]
    t.append(f"10\n{seq(10,-20,20)}")
    t.append(f"1000\n{seq(1000)}")
    t.append("25000\n"+" ".join(["1000000000"]*12500+["-999999999"]*12500))
    t.append(f"25000\n{seq(25000)}")
    return [x+"\n" for x in t]
ins = gen()
assert len(ins) == 15
out = []
for i in ins:
    r = subprocess.run(["python3", f"loigiai/{CODE}.py"], input=i, capture_output=True, text=True, timeout=10).stdout
    out.append([i, r])
json.dump(out, open(f"test-sinh/{CODE}.json", "w"), ensure_ascii=False, indent=1)
