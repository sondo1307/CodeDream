T = [('a',0),('z',0),('z',1),('a',25),('a',26),('m',13),('b',1000000000),('z',1000000000),('q',999999999),('c',52),('x',3),('e',27),('k',123456789),('w',4),('h',51)]

import json, subprocess, sys
sol = sys.argv[1]
out = []
for t in T:
    inp = ''.join(str(v) + '\n' for v in t)
    r = subprocess.run(['python3', sol], input=inp, capture_output=True, text=True, check=True)
    out.append([inp, r.stdout])
json.dump(out, open(sys.argv[2], 'w'), ensure_ascii=False, indent=1)
print(len(out))
