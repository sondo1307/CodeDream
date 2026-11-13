import json,random,subprocess,os
random.seed(116)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
M=10**6
T=["1 1 1\n","1 2 2\n","1 2 1\n","1 1 2\n","5 10 10\n","5 9 100\n","5 100 9\n","%d %d %d\n"%(M,M,M),"%d %d %d\n"%(M//2,M,M),"%d %d %d\n"%(M//2,M,M-1),"500000 1000000 999999\n","3 6 1000000\n","3 7 5\n"]
for _ in range(2):T.append("%d %d %d\n"%(R(1,M//2),R(1,M),R(1,M)))
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNRPOSEZ2.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNRPOSEZ2.json','w'),indent=1)
print('PNRPOSEZ2',[o.strip().replace(chr(10),'/') for _,o in out])
