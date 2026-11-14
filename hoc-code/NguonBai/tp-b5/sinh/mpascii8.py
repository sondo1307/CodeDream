T = [('a',0),('z',0),('m',0),('a',1),('z',1),('b',25),('c',26),('n',13),('a',1000000000),('z',1000000000),('k',999999999),('q',27),('y',52),('g',123456789),('t',7)]

import json, subprocess, sys
sol = sys.argv[1]
out = []
for t in T:
    inp = ''.join(str(v) + '\n' for v in t)
    r = subprocess.run(['python3', sol], input=inp, capture_output=True, text=True, check=True)
    out.append([inp, r.stdout])
json.dump(out, open(sys.argv[2], 'w'), ensure_ascii=False, indent=1)
print(len(out))
