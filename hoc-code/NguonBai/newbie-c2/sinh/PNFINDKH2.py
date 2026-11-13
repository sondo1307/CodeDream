import json,random,subprocess,os
random.seed(128)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
M=10**18
T=["1 1\n","4 4\n","5 5\n","6 5\n","6 6\n","7 5\n","8 5\n","11 11\n","%d %d\n"%(M,M),"%d 1\n"%M,"%d %d\n"%(M-2,M-2),"%d %d\n"%(M-6,M-7),"%d %d\n"%(M-5,M-8)]
for _ in range(2):
    n=R(1,M);T.append("%d %d\n"%(n,R(1,n)))
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNFINDKH2.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNFINDKH2.json','w'),indent=1)
print('PNFINDKH2',[o.strip().replace(chr(10),'/') for _,o in out])
