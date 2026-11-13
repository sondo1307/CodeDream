import json,random,subprocess,os
random.seed(123)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
T=["0\n","1\n","-1\n","2\n","-4\n","4\n","8\n","-8\n","729\n","-64\n","1000000000\n","-1000000000\n","999950884\n","997002999\n","-997002999\n"]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNRTNUM.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNRTNUM.json','w'),indent=1)
print('PNRTNUM',[o.strip().replace(chr(10),'/') for _,o in out])
