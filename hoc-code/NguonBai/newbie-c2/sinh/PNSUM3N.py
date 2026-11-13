import json,random,subprocess,os
random.seed(124)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
T=["1\n","2\n","3\n","6\n","9\n","7\n","999999999\n","1000000000\n","999999998\n","4\n","5\n","12\n","%d\n"%(3*R(2,3*10**8)),"%d\n"%(3*R(1,3*10**8)+1),"300000000\n"]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNSUM3N.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNSUM3N.json','w'),indent=1)
print('PNSUM3N',[o.strip().replace(chr(10),'/') for _,o in out])
