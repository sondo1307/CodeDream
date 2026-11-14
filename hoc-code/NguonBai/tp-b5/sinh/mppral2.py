T = [('a','z'),('a','b'),('y','z'),('a','c'),('m','n'),('c','x'),('k','q'),('e','f'),('b','y'),('h','t'),('p','z'),('a','m'),('n','z'),('d','w'),('g','h')]

import json, subprocess, sys
sol = sys.argv[1]
out = []
for t in T:
    inp = ''.join(str(v) + '\n' for v in t)
    r = subprocess.run(['python3', sol], input=inp, capture_output=True, text=True, check=True)
    out.append([inp, r.stdout])
json.dump(out, open(sys.argv[2], 'w'), ensure_ascii=False, indent=1)
print(len(out))
