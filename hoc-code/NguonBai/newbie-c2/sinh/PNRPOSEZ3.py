import json,random,subprocess,os
random.seed(117)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
M=10**6
T=["1 1 1\n","2 2 1\n","1 1 2\n","3 4 2\n","3 4 3\n","6 8 5\n","8 6 4\n","%d %d %d\n"%(M,M,M),"%d %d %d\n"%(M,M,M//2),"600000 800000 500000\n","600000 800001 500000\n","1 %d %d\n"%(M,M//2),"1 %d %d\n"%(M-1,M//2)]
for _ in range(2):T.append("%d %d %d\n"%(R(1,M),R(1,M),R(1,M)))
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNRPOSEZ3.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNRPOSEZ3.json','w'),indent=1)
print('PNRPOSEZ3',[o.strip().replace(chr(10),'/') for _,o in out])
