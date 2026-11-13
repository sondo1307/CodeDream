import json, random, subprocess, os
os.chdir(os.path.dirname(os.path.abspath(__file__)) + "/..")
CODE = "PNMOD6"
random.seed(1903)
def gen():
    M = 10**18
    R = lambda: random.randint(-M, M)
    t = ["10 1 13 1934 5 97\n", f"{M} {M} {M} {M} {M} 1000000000\n", f"{-M} {-M} {-M} {-M} {-M} 999999937\n",
         f"{M-1} {M-3} {M-7} {M-9} {M-11} 999999937\n", "0 0 0 0 0 1\n", f"{-M+1} {M-1} 3 5 7 1\n",
         "-1 1 1 1 1 1000000000\n", "-123456789123 987654321 -555 444 333 1000000000\n"]
    while len(t) < 15:
        t.append(f"{R()} {R()} {R()} {R()} {R()} {random.randint(1,10**9)}\n")
    return t
ins = gen()
assert len(ins) == 15
out = []
for i in ins:
    r = subprocess.run(["python3", f"loigiai/{CODE}.py"], input=i, capture_output=True, text=True).stdout
    out.append([i, r])
json.dump(out, open(f"test-sinh/{CODE}.json", "w"), ensure_ascii=False, indent=1)
