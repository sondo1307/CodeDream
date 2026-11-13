import random, json
random.seed(20)
T = ['10','1','2','3','4','1000000000','999999937','735134400','20122007','20122006','536870912','999999999','123456789','%d' % random.randint(1, 10**9),'%d' % random.randint(1, 10**6)]
print(json.dumps([t+'\n' for t in T]))
