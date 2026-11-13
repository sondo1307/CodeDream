import sys, random, json
random.seed(170)
def ro(L): return random.choice('1234567')+''.join(random.choice('01234567') for _ in range(L-1))
T=['1\n1\n','7\n1\n','7\n7\n','7'*100+'\n1\n','7'*100+'\n'+'7'*100+'\n','1'+'0'*99+'\n'+'1'+'0'*99+'\n','1\n'+'7'*100+'\n']
while len(T)<15:
    T.append(ro(random.randint(1,100))+'\n'+ro(random.randint(1,100))+'\n')
print(json.dumps(T))
