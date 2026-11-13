import random, json
random.seed(16)
T = ['0','1','2','4','11','23192','77','908','2000000000','1999999999','1234567891','1000000007','86420','137','%d' % random.randint(10**9, 2*10**9)]
print(json.dumps([t+'\n' for t in T]))
