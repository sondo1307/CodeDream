import json,random,subprocess,os
random.seed(122)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
T=["0\n","1\n","2\n","4\n","5\n","16\n","999950884\n","999950885\n","1000000000\n","999999999\n","24\n","25\n","26\n","3\n","%d\n"%R(1,10**9)]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNSQRNUM2.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNSQRNUM2.json','w'),indent=1)
print('PNSQRNUM2',[o.strip().replace(chr(10),'/') for _,o in out])
