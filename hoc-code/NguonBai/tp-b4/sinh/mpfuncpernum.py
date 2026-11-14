import json, subprocess, sys
ns = [1, 2, 6, 28, 496, 8128, 33550336, 12, 27, 100, 999999937, 1000000000, 8127, 33550337, 735134400]
tests = []
for n in ns:
    inp = f"{n}\n"
    out = subprocess.run([sys.executable, "loigiai/mpfuncpernum.py"], input=inp, capture_output=True, text=True).stdout
    tests.append([inp, out])
json.dump(tests, open("test-sinh/mpfuncpernum.json", "w"), indent=1)
