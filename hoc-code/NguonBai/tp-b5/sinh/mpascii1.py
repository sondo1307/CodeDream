import random
cs = ['A','a','Z','z','0','9','!','~','#','m','Q','@','5','}','{']
xs = [33,126,65,90,97,122,48,57,64,33,100,35,126,77,50]
T = [(cs[i], xs[i]) for i in range(15)]

import json, subprocess, sys
sol = sys.argv[1]
out = []
for t in T:
    inp = ''.join(str(v) + '\n' for v in t)
    r = subprocess.run(['python3', sol], input=inp, capture_output=True, text=True, check=True)
    out.append([inp, r.stdout])
json.dump(out, open(sys.argv[2], 'w'), ensure_ascii=False, indent=1)
print(len(out))
