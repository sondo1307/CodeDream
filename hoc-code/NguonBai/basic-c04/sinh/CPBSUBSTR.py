import random,json
random.seed(82);T=[]
for s in ['a','aa','ab','aaaaa','abcde','abab','zzzzzzzzzz'+'a']:T.append(s+'\n')
for k in range(5):T.append(''.join(random.choice('ab' if k<2 else 'abcdefghijklmnopqrstuvwxyz') for _ in range(random.randint(5,50)))+'\n')
T.append('a'*200+'\n')
T.append(''.join(random.choice('abcdefghijklmnopqrstuvwxyz') for _ in range(200))+'\n')
T.append(('abc'*67)[:200]+'\n')
print(json.dumps(T))
