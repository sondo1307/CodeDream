import json,random,subprocess,os
random.seed(118)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
M=10**18
T=["1 1 1\n","2 1 1\n","%d %d %d\n"%(M,M,M),"%d 1 %d\n"%(M-1,M),"7 3 4\n","100 50 50\n","999999999999999999 123456789012345678 987654321098765432\n"]
for _ in range(8):T.append("%d %d %d\n"%(R(1,M),R(1,M),R(1,M)))
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNFINDNUM.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNFINDNUM.json','w'),indent=1)
print('PNFINDNUM',[o.strip().replace(chr(10),'/') for _,o in out])
