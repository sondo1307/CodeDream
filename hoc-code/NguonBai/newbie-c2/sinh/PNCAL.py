import sys, random, json
random.seed(63)
T = []
for t in ['1000 1000 *','-1000 1000 *','1000 -0.5 /','0 7 +','-1000 -1000 -','5 2 /','1 3 /','-2.5 0.4 *','7.25 -3.75 -','0.01 1000 /']: T.append(t+'\n')
ops='+-*/'
while len(T)<15:
    a=round(random.uniform(-1000,1000),2); b=round(random.uniform(-1000,1000),2) or 1.5
    T.append('%s %s %s\n'%(a,b,ops[len(T)%4]))
print(json.dumps(T))
