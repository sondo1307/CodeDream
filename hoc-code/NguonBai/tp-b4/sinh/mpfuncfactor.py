import json, subprocess, sys
ns = [1, 2, 3, 4, 5, 6, 7, 10, 12, 13, 15, 20, 21, 25, 30]
tests = []
for n in ns:
    inp = f"{n}\n"
    out = subprocess.run([sys.executable, "loigiai/mpfuncfactor.py"], input=inp, capture_output=True, text=True).stdout
    tests.append([inp, out])
json.dump(tests, open("test-sinh/mpfuncfactor.json", "w"), indent=1)
