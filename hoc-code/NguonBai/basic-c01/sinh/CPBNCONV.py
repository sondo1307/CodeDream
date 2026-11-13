import sys, random, json
random.seed(169)
def rb(L): return '1'+''.join(random.choice('01') for _ in range(L-1))
T=['1\n','10\n','111\n','1000\n','11111111\n','1'*200+'\n','1'+'0'*199+'\n','1'*199+'\n','1'+'0'*198+'\n']
while len(T)<15:
    T.append(rb(random.randint(2,200))+'\n')
print(json.dumps(T))
