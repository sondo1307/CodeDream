import json,random,subprocess,os
random.seed(129)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
M=10**18
T=["1 1 1\n","5 3 1\n","5 3 10\n","10 7 3\n","11 11 3\n","11 10 3\n","%d %d %d\n"%(M,M,M),"%d %d 1\n"%(M,M//2),"%d %d %d\n"%(M,M,M-1),"%d %d %d\n"%(M,M-1,M//3),"%d 1 %d\n"%(M,M//2)]
for _ in range(4):
    n=R(1,M);T.append("%d %d %d\n"%(n,R(1,n),R(1,[10**6,M][_%2])))
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNFINDKH3.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNFINDKH3.json','w'),indent=1)
print('PNFINDKH3',[o.strip().replace(chr(10),'/') for _,o in out])
