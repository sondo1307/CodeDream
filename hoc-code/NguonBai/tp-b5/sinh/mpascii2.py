T = [(n,) for n in [1,26,2,25,13,10,5,20,14,3,24,7,18,11,16]]

import json, subprocess, sys
sol = sys.argv[1]
out = []
for t in T:
    inp = ''.join(str(v) + '\n' for v in t)
    r = subprocess.run(['python3', sol], input=inp, capture_output=True, text=True, check=True)
    out.append([inp, r.stdout])
json.dump(out, open(sys.argv[2], 'w'), ensure_ascii=False, indent=1)
print(len(out))
