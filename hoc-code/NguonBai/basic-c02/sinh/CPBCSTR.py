import random,json,string
random.seed(42);T=[]
for s in ['a','A','aA','0','   ','!@#$%^&*()','Hello World 2024','abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789','zzzZZZ999']: T.append(s+'\n')
al=string.ascii_letters+string.digits+' .,!?-_'
for k in [10,50,100,200,255,255]:
    T.append(''.join(random.choice(al) for _ in range(k))+'\n')
print(json.dumps(T))
